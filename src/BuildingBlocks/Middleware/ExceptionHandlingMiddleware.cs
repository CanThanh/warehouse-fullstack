using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace BuildingBlocks.Middleware;

/// <summary>
/// Global exception handling middleware
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message, errors) = exception switch
        {
            Exceptions.NotFoundException notFound => 
                (HttpStatusCode.NotFound, notFound.Message, null),
            
            Exceptions.ValidationException validation => 
                (HttpStatusCode.BadRequest, validation.Message, validation.Errors),
            
            Exceptions.UnauthorizedException unauthorized => 
                (HttpStatusCode.Unauthorized, unauthorized.Message, null),
            
            Exceptions.ForbiddenException forbidden => 
                (HttpStatusCode.Forbidden, forbidden.Message, null),
            
            Exceptions.ConflictException conflict => 
                (HttpStatusCode.Conflict, conflict.Message, null),
            
            _ => (HttpStatusCode.InternalServerError, "An internal server error occurred", null)
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new ErrorResponse
        {
            StatusCode = (int)statusCode,
            Message = message,
            Errors = errors
        };

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}

public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string[]>? Errors { get; set; }
}
