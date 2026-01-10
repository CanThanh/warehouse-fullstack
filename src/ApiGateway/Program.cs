using BuildingBlocks.Behaviors;
using BuildingBlocks.Caching;
using BuildingBlocks.Middleware;
using BuildingBlocks.Search;
using BuildingBlocks.Security;
using Identity.Data;
using Authorization.Data;
using Authorization.Services;
using Warehouse.Data;
using Asset.Data;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Nest;
using Serilog;
using Serilog.Sinks.Elasticsearch;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "FullstackBoilerplate")
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(builder.Configuration["Elasticsearch:Uri"] ?? "http://localhost:9200"))
    {
        AutoRegisterTemplate = true,
        IndexFormat = $"logs-{DateTime.UtcNow:yyyy-MM}",
        NumberOfReplicas = 1,
        NumberOfShards = 2
    })
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

// Add CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? new[] { "http://localhost:4200" };
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              .WithExposedHeaders("X-Correlation-ID");
    });
});

// Add Database Contexts
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var serverVersion = new MySqlServerVersion(new Version(8, 0, 35));

builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseMySql(connectionString, serverVersion));

builder.Services.AddDbContext<AuthorizationDbContext>(options =>
    options.UseMySql(connectionString, serverVersion));

builder.Services.AddDbContext<WarehouseDbContext>(options =>
    options.UseMySql(connectionString, serverVersion));

builder.Services.AddDbContext<AssetDbContext>(options =>
    options.UseMySql(connectionString, serverVersion));

// Add Redis Cache
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:Configuration"];
    options.InstanceName = builder.Configuration["Redis:InstanceName"];
});

// Add Elasticsearch
var elasticsearchUri = builder.Configuration["Elasticsearch:Uri"] ?? "http://localhost:9200";
var settings = new ConnectionSettings(new Uri(elasticsearchUri))
    .DefaultIndex(builder.Configuration["Elasticsearch:DefaultIndex"] ?? "fullstack-boilerplate")
    .EnableDebugMode()
    .PrettyJson();

builder.Services.AddSingleton<IElasticClient>(new ElasticClient(settings));

// Add BuildingBlocks services
builder.Services.AddScoped<ICacheService, RedisCacheService>();
builder.Services.AddScoped<IElasticsearchService, ElasticsearchService>();
//builder.Services.AddValidatorsFromAssembly(typeof(Identity.Features.Register.RegisterCommandValidator).Assembly);
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());
});

// Add JWT Authentication
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "FullstackBoilerplate";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "FullstackBoilerplateClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Fullstack Boilerplate API",
        Version = "v1",
        Description = "A comprehensive fullstack boilerplate with .NET backend and Angular frontend",
        Contact = new OpenApiContact
        {
            Name = "Your Name",
            Email = "your.email@example.com"
        }
    });

    // Add JWT authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddRedis(builder.Configuration["Redis:Configuration"] ?? "localhost:6379", name: "redis");

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseSerilogRequestLogging();

// Add custom middleware
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Fullstack Boilerplate API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at app root
    });
}

app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseMiddleware<JwtAuthenticationMiddleware>();
app.UseAuthorization();

app.MapControllers();

// Map Health Checks
app.MapHealthChecks("/health");

// Map API endpoints
app.MapGroup("/api/auth").MapAuthEndpoints();
app.MapGroup("/api/users").MapUsersEndpoints().RequireAuthorization();
app.MapGroup("/api/roles").MapRolesEndpoints().RequireAuthorization();
app.MapGroup("/api/groups").MapGroupsEndpoints().RequireAuthorization();
app.MapGroup("/api/menus").MapMenusEndpoints().RequireAuthorization();
app.MapGroup("/api/user-groups").MapUserGroupsEndpoints().RequireAuthorization();
app.MapGroup("/api/user-roles").MapUserRolesEndpoints().RequireAuthorization();
app.MapGroup("/api/group-roles").MapGroupRolesEndpoints().RequireAuthorization();
app.MapGroup("/api/role-menu-permissions").MapRoleMenuPermissionsEndpoints().RequireAuthorization();
app.MapGroup("/api/permissions").MapPermissionsEndpoints().RequireAuthorization();

// Warehouse routes
app.MapGroup("/api/warehouse/warehouses").MapWarehousesEndpoints().RequireAuthorization();
app.MapGroup("/api/warehouse/products").MapProductsEndpoints().RequireAuthorization();
app.MapGroup("/api/warehouse/categories").MapCategoriesEndpoints().RequireAuthorization();
app.MapGroup("/api/warehouse/inventory").MapInventoryEndpoints().RequireAuthorization();

// Asset routes
app.MapGroup("/api/asset/categories").MapAssetCategoriesEndpoints().RequireAuthorization();
app.MapGroup("/api/asset/departments").MapAssetDepartmentsEndpoints().RequireAuthorization();
app.MapGroup("/api/asset/assets").MapAssetsEndpoints().RequireAuthorization();
app.MapGroup("/api/asset/warranty").MapWarrantyEndpoints().RequireAuthorization();
app.MapGroup("/api/asset/reports").MapAssetReportsEndpoints().RequireAuthorization();
app.MapGroup("/api/asset/excel").MapExcelEndpoints().RequireAuthorization();
app.MapGroup("/api/asset/barcode").MapBarcodeEndpoints().RequireAuthorization();

app.Run();

// Extension methods for endpoint mapping
public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/register", async (
            Identity.Features.Register.RegisterCommand command,
            MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Register")
        .WithTags("Authentication")
        .Produces<Identity.Features.Register.RegisterResponse>(200)
        .Produces(400);

        group.MapPost("/login", async (
            Identity.Features.Login.LoginCommand command,
            MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Login")
        .WithTags("Authentication")
        .Produces<Identity.Features.Login.LoginResponse>(200)
        .Produces(400);

        group.MapPost("/refresh-token", async (
            Identity.Features.RefreshToken.RefreshTokenCommand command,
            MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("RefreshToken")
        .WithTags("Authentication")
        .Produces<Identity.Features.RefreshToken.RefreshTokenResponse>(200)
        .Produces(400);

        group.MapPost("/forgot-password", async (
            Identity.Features.ForgotPassword.ForgotPasswordCommand command,
            MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("ForgotPassword")
        .WithTags("Authentication")
        .Produces<Identity.Features.ForgotPassword.ForgotPasswordResponse>(200)
        .Produces(400);

        group.MapPost("/reset-password", async (
            Identity.Features.ResetPassword.ResetPasswordCommand command,
            MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("ResetPassword")
        .WithTags("Authentication")
        .Produces<Identity.Features.ResetPassword.ResetPasswordResponse>(200)
        .Produces(400);

        return group;
    }
}

// Users endpoints
public static class UsersEndpoints
{
    public static RouteGroupBuilder MapUsersEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortBy,
            string? sortDirection,
            MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.Users.GetUsersQuery(
                pageNumber, pageSize, searchTerm, sortBy, sortDirection);
            var result = await mediator.Send(query);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("GetUsers")
        .WithTags("Users")
        .Produces<Authorization.Features.Users.GetUsersResponse>(200);

        group.MapGet("/{id}", async (
            Guid id,
            MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.Users.GetUserByIdQuery(id);
            var result = await mediator.Send(query);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        })
        .WithName("GetUserById")
        .WithTags("Users")
        .Produces<Authorization.Features.Users.UserDetailDto>(200);

        group.MapPost("/", async (
            Authorization.Features.Users.CreateUserCommand command,
            MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/users/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CreateUser")
        .WithTags("Users")
        .Produces<Authorization.Features.Users.UserDto>(201);

        group.MapPut("/{id}", async (
            Guid id,
            Authorization.Features.Users.UpdateUserCommand command,
            MediatR.IMediator mediator) =>
        {
            if (id != command.Id)
            {
                return Results.BadRequest(new { error = "ID mismatch" });
            }

            var result = await mediator.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("UpdateUser")
        .WithTags("Users")
        .Produces<Authorization.Features.Users.UserDto>(200);

        group.MapDelete("/{id}", async (
            Guid id,
            MediatR.IMediator mediator) =>
        {
            var command = new Authorization.Features.Users.DeleteUserCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        })
        .WithName("DeleteUser")
        .WithTags("Users")
        .Produces<string>(200);

        return group;
    }
}


// Roles endpoints
public static class RolesEndpoints
{
    public static RouteGroupBuilder MapRolesEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortBy,
            string? sortDirection,
            MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.Roles.GetRoles.GetRolesQuery(
                pageNumber, pageSize, searchTerm, sortBy, sortDirection);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("GetRoles")
        .WithTags("Roles")
        .Produces<Authorization.Features.Roles.GetRoles.GetRolesResponse>(200);

        group.MapPost("/", async (Authorization.Features.Roles.GetRoles.CreateRoleCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/roles/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateRole").WithTags("Roles");

        group.MapPut("/{id}", async (Guid id, Authorization.Features.Roles.GetRoles.UpdateRoleCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateRole").WithTags("Roles");

        group.MapDelete("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var command = new Authorization.Features.Roles.GetRoles.DeleteRoleCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("DeleteRole").WithTags("Roles");

        return group;
    }
}

// Groups endpoints
public static class GroupsEndpoints
{
    public static RouteGroupBuilder MapGroupsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortBy,
            string? sortDirection,
            MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.Groups.GetGroupsQuery(
                pageNumber, pageSize, searchTerm, sortBy, sortDirection);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("GetGroups")
        .WithTags("Groups")
        .Produces<Authorization.Features.Groups.GetGroupsResponse>(200);

        group.MapPost("/", async (Authorization.Features.Groups.CreateGroupCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/groups/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateGroup").WithTags("Groups");

        group.MapPut("/{id}", async (Guid id, Authorization.Features.Groups.UpdateGroupCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateGroup").WithTags("Groups");

        group.MapDelete("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var command = new Authorization.Features.Groups.DeleteGroupCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("DeleteGroup").WithTags("Groups");

        return group;
    }
}

// Menus endpoints
public static class MenusEndpoints
{
    public static RouteGroupBuilder MapMenusEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? sortBy,
            string? sortDirection,
            MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.Menus.GetMenusQuery(
                pageNumber, pageSize, searchTerm, sortBy, sortDirection);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("GetMenus")
        .WithTags("Menus")
        .Produces<Authorization.Features.Menus.GetMenusResponse>(200);

        group.MapPost("/", async (Authorization.Features.Menus.CreateMenuCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/menus/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateMenu").WithTags("Menus");

        group.MapPut("/{id}", async (Guid id, Authorization.Features.Menus.UpdateMenuCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateMenu").WithTags("Menus");

        group.MapDelete("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var command = new Authorization.Features.Menus.DeleteMenuCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("DeleteMenu").WithTags("Menus");

        return group;
    }
}

// UserGroups endpoints
public static class UserGroupsEndpoints
{
    public static RouteGroupBuilder MapUserGroupsEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (Authorization.Features.UserGroups.AddUserToGroupCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AddUserToGroup").WithTags("UserGroups");

        group.MapDelete("/", async (Guid userId, Guid groupId, MediatR.IMediator mediator) =>
        {
            var command = new Authorization.Features.UserGroups.RemoveUserFromGroupCommand(userId, groupId);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RemoveUserFromGroup").WithTags("UserGroups");

        group.MapGet("/users/{userId}", async (Guid userId, MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.UserGroups.GetUserGroupsQuery(userId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetUserGroups").WithTags("UserGroups");

        group.MapGet("/groups/{groupId}", async (Guid groupId, MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.UserGroups.GetGroupUsersQuery(groupId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetGroupUsers").WithTags("UserGroups");

        return group;
    }
}

// UserRoles endpoints
public static class UserRolesEndpoints
{
    public static RouteGroupBuilder MapUserRolesEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (Authorization.Features.UserRoles.AssignRoleToUserCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignRoleToUser").WithTags("UserRoles");

        group.MapDelete("/", async (Guid userId, Guid roleId, MediatR.IMediator mediator) =>
        {
            var command = new Authorization.Features.UserRoles.RemoveRoleFromUserCommand(userId, roleId);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RemoveRoleFromUser").WithTags("UserRoles");

        group.MapGet("/users/{userId}", async (Guid userId, MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.UserRoles.GetUserRolesQuery(userId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetUserRoles").WithTags("UserRoles");

        group.MapGet("/roles/{roleId}", async (Guid roleId, MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.UserRoles.GetRoleUsersQuery(roleId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetRoleUsers").WithTags("UserRoles");

        return group;
    }
}

// GroupRoles endpoints
public static class GroupRolesEndpoints
{
    public static RouteGroupBuilder MapGroupRolesEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (Authorization.Features.GroupRoles.AssignRoleToGroupCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignRoleToGroup").WithTags("GroupRoles");

        group.MapDelete("/", async (Guid groupId, Guid roleId, MediatR.IMediator mediator) =>
        {
            var command = new Authorization.Features.GroupRoles.RemoveRoleFromGroupCommand(groupId, roleId);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RemoveRoleFromGroup").WithTags("GroupRoles");

        group.MapGet("/groups/{groupId}", async (Guid groupId, MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.GroupRoles.GetGroupRolesQuery(groupId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetGroupRoles").WithTags("GroupRoles");

        group.MapGet("/roles/{roleId}", async (Guid roleId, MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.GroupRoles.GetRoleGroupsQuery(roleId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetRoleGroups").WithTags("GroupRoles");

        return group;
    }
}

// RoleMenuPermissions endpoints
public static class RoleMenuPermissionsEndpoints
{
    public static RouteGroupBuilder MapRoleMenuPermissionsEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (Authorization.Features.RoleMenuPermissions.SetRoleMenuPermissionsCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SetRoleMenuPermissions").WithTags("RoleMenuPermissions");

        group.MapGet("/roles/{roleId}", async (Guid roleId, MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.RoleMenuPermissions.GetRoleMenuPermissionsQuery(roleId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetRoleMenuPermissions").WithTags("RoleMenuPermissions");

        group.MapGet("/menus/{menuId}", async (Guid menuId, MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.RoleMenuPermissions.GetMenuRolePermissionsQuery(menuId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetMenuRolePermissions").WithTags("RoleMenuPermissions");

        group.MapDelete("/", async (Guid roleId, Guid menuId, MediatR.IMediator mediator) =>
        {
            var command = new Authorization.Features.RoleMenuPermissions.DeleteRoleMenuPermissionCommand(roleId, menuId);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DeleteRoleMenuPermission").WithTags("RoleMenuPermissions");

        return group;
    }
}

// Permissions endpoints
public static class PermissionsEndpoints
{
    public static RouteGroupBuilder MapPermissionsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/users/{userId}", async (Guid userId, MediatR.IMediator mediator) =>
        {
            var query = new Authorization.Features.Permissions.GetUserPermissionsQuery(userId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetUserPermissions").WithTags("Permissions");

        return group;
    }
}

// Warehouse endpoints
public static class WarehousesEndpoints
{
    public static RouteGroupBuilder MapWarehousesEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (int pageNumber, int pageSize, string? searchTerm, MediatR.IMediator mediator) =>
        {
            var query = new Warehouse.Features.Warehouses.GetWarehousesQuery(pageNumber, pageSize, searchTerm);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetWarehouses").WithTags("Warehouses");

        group.MapGet("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var query = new Warehouse.Features.Warehouses.GetWarehouseByIdQuery(id);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("GetWarehouseById").WithTags("Warehouses");

        group.MapPost("/", async (Warehouse.Features.Warehouses.CreateWarehouseCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/warehouse/warehouses/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateWarehouse").WithTags("Warehouses");

        group.MapPut("/{id}", async (Guid id, Warehouse.Features.Warehouses.UpdateWarehouseCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateWarehouse").WithTags("Warehouses");

        group.MapDelete("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var command = new Warehouse.Features.Warehouses.DeleteWarehouseCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.Error });
        }).WithName("DeleteWarehouse").WithTags("Warehouses");

        return group;
    }
}

// Products endpoints
public static class ProductsEndpoints
{
    public static RouteGroupBuilder MapProductsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (int pageNumber, int pageSize, string? searchTerm, Guid? categoryId, MediatR.IMediator mediator) =>
        {
            var query = new Warehouse.Features.Products.GetProductsQuery(pageNumber, pageSize, searchTerm, categoryId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetProducts").WithTags("Products");

        group.MapGet("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var query = new Warehouse.Features.Products.GetProductByIdQuery(id);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("GetProductById").WithTags("Products");

        group.MapPost("/", async (Warehouse.Features.Products.CreateProductCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/warehouse/products/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateProduct").WithTags("Products");

        group.MapPut("/{id}", async (Guid id, Warehouse.Features.Products.UpdateProductCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateProduct").WithTags("Products");

        group.MapDelete("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var command = new Warehouse.Features.Products.DeleteProductCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.Error });
        }).WithName("DeleteProduct").WithTags("Products");

        return group;
    }
}

// Categories endpoints
public static class CategoriesEndpoints
{
    public static RouteGroupBuilder MapCategoriesEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (int pageNumber, int pageSize, string? searchTerm, MediatR.IMediator mediator) =>
        {
            var query = new Warehouse.Features.Categories.GetCategoriesQuery(pageNumber, pageSize, searchTerm);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetCategories").WithTags("Categories");

        group.MapPost("/", async (Warehouse.Features.Categories.CreateCategoryCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/warehouse/categories/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateCategory").WithTags("Categories");

        group.MapPut("/{id}", async (Guid id, Warehouse.Features.Categories.UpdateCategoryCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateCategory").WithTags("Categories");

        group.MapDelete("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var command = new Warehouse.Features.Categories.DeleteCategoryCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.Error });
        }).WithName("DeleteCategory").WithTags("Categories");

        return group;
    }
}

// Inventory endpoints
public static class InventoryEndpoints
{
    public static RouteGroupBuilder MapInventoryEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (int pageNumber, int pageSize, Guid? warehouseId, string? searchTerm, MediatR.IMediator mediator) =>
        {
            var query = new Warehouse.Features.Inventory.GetInventoryQuery(pageNumber, pageSize, warehouseId, searchTerm);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetInventory").WithTags("Inventory");

        group.MapPost("/stock-in", async (Warehouse.Features.Inventory.StockInCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("StockIn").WithTags("Inventory");

        group.MapPost("/stock-out", async (Warehouse.Features.Inventory.StockOutCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("StockOut").WithTags("Inventory");

        group.MapPost("/transfer", async (Warehouse.Features.Inventory.TransferStockCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TransferStock").WithTags("Inventory");

        return group;
    }
}

// Asset Categories endpoints
public static class AssetCategoriesEndpoints
{
    public static RouteGroupBuilder MapAssetCategoriesEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (int pageNumber, int pageSize, string? searchTerm, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Categories.GetAssetCategoriesQuery(pageNumber, pageSize, searchTerm);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetAssetCategories").WithTags("AssetCategories");

        group.MapPost("/", async (Asset.Features.Categories.CreateAssetCategoryCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/asset/categories/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateAssetCategory").WithTags("AssetCategories");

        group.MapPut("/{id}", async (Guid id, Asset.Features.Categories.UpdateAssetCategoryCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateAssetCategory").WithTags("AssetCategories");

        group.MapDelete("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var command = new Asset.Features.Categories.DeleteAssetCategoryCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.Error });
        }).WithName("DeleteAssetCategory").WithTags("AssetCategories");

        return group;
    }
}

// Asset Departments endpoints
public static class AssetDepartmentsEndpoints
{
    public static RouteGroupBuilder MapAssetDepartmentsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (int pageNumber, int pageSize, string? searchTerm, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Departments.GetDepartmentsQuery(pageNumber, pageSize, searchTerm);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetDepartments").WithTags("Departments");

        group.MapPost("/", async (Asset.Features.Departments.CreateDepartmentCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/asset/departments/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateDepartment").WithTags("Departments");

        group.MapPut("/{id}", async (Guid id, Asset.Features.Departments.UpdateDepartmentCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateDepartment").WithTags("Departments");

        group.MapDelete("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var command = new Asset.Features.Departments.DeleteDepartmentCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.Error });
        }).WithName("DeleteDepartment").WithTags("Departments");

        return group;
    }
}

// Assets endpoints
public static class AssetsEndpoints
{
    public static RouteGroupBuilder MapAssetsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (int pageNumber, int pageSize, string? searchTerm, Guid? categoryId, Guid? departmentId, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Assets.GetAssetsQuery(pageNumber, pageSize, searchTerm, categoryId, departmentId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetAssets").WithTags("Assets");

        group.MapGet("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Assets.GetAssetByIdQuery(id);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("GetAssetById").WithTags("Assets");

        group.MapPost("/", async (Asset.Features.Assets.CreateAssetCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/asset/assets/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateAsset").WithTags("Assets");

        group.MapPut("/{id}", async (Guid id, Asset.Features.Assets.UpdateAssetCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateAsset").WithTags("Assets");

        group.MapDelete("/{id}", async (Guid id, MediatR.IMediator mediator) =>
        {
            var command = new Asset.Features.Assets.DeleteAssetCommand(id);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(new { error = result.Error });
        }).WithName("DeleteAsset").WithTags("Assets");

        return group;
    }
}

// Warranty endpoints
public static class WarrantyEndpoints
{
    public static RouteGroupBuilder MapWarrantyEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (int pageNumber, int pageSize, string? searchTerm, Guid? assetId, Asset.Entities.WarrantyClaimStatus? status, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Warranty.GetWarrantyClaimsQuery(pageNumber, pageSize, searchTerm, assetId, status);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetWarrantyClaims").WithTags("Warranty");

        group.MapPost("/", async (Asset.Features.Warranty.CreateWarrantyClaimCommand command, MediatR.IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Created($"/api/asset/warranty/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CreateWarrantyClaim").WithTags("Warranty");

        group.MapPut("/{id}", async (Guid id, Asset.Features.Warranty.UpdateWarrantyClaimCommand command, MediatR.IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest(new { error = "ID mismatch" });
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("UpdateWarrantyClaim").WithTags("Warranty");

        group.MapGet("/expiring", async (int daysUntilExpiry, int pageNumber, int pageSize, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Warranty.GetExpiringWarrantyAssetsQuery(daysUntilExpiry, pageNumber, pageSize);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetExpiringWarrantyAssets").WithTags("Warranty");

        return group;
    }
}

// Asset Reports endpoints
public static class AssetReportsEndpoints
{
    public static RouteGroupBuilder MapAssetReportsEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/dashboard", async (MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Reports.GetAssetDashboardQuery();
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetAssetDashboard").WithTags("AssetReports");

        group.MapGet("/depreciation", async (int? year, Guid? categoryId, Guid? departmentId, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Reports.GetDepreciationReportQuery(year, categoryId, departmentId);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetDepreciationReport").WithTags("AssetReports");

        group.MapGet("/value-by-category", async (MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Reports.GetAssetValueByCategoryQuery();
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetAssetValueByCategory").WithTags("AssetReports");

        group.MapGet("/value-by-department", async (MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Reports.GetAssetValueByDepartmentQuery();
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GetAssetValueByDepartment").WithTags("AssetReports");

        return group;
    }
}

// Excel endpoints
public static class ExcelEndpoints
{
    public static RouteGroupBuilder MapExcelEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/export", async (Guid? categoryId, Guid? departmentId, Asset.Entities.AssetStatus? status, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Excel.ExportAssetsToExcelQuery(categoryId, departmentId, status);
            var result = await mediator.Send(query);
            return result.IsSuccess 
                ? Results.File(result.Value.FileContent, result.Value.ContentType, result.Value.FileName)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ExportAssetsToExcel").WithTags("Excel");

        group.MapGet("/template", async (MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Excel.GetImportTemplateQuery();
            var result = await mediator.Send(query);
            return result.IsSuccess 
                ? Results.File(result.Value.FileContent, result.Value.ContentType, result.Value.FileName)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GetImportTemplate").WithTags("Excel");

        group.MapPost("/import", async (HttpRequest request, MediatR.IMediator mediator) =>
        {
            var form = await request.ReadFormAsync();
            var file = form.Files.GetFile("file");
            if (file == null) return Results.BadRequest(new { error = "No file uploaded" });

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            
            var validateOnly = form.ContainsKey("validateOnly") && form["validateOnly"] == "true";
            var command = new Asset.Features.Excel.ImportAssetsFromExcelCommand(stream.ToArray(), validateOnly);
            var result = await mediator.Send(command);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ImportAssetsFromExcel").WithTags("Excel").DisableAntiforgery();

        return group;
    }
}

// Barcode endpoints
public static class BarcodeEndpoints
{
    public static RouteGroupBuilder MapBarcodeEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/qr/{id}", async (Guid id, int? size, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Barcode.GenerateQRCodeQuery(id, size ?? 300);
            var result = await mediator.Send(query);
            return result.IsSuccess 
                ? Results.File(result.Value.ImageData, result.Value.ContentType)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GenerateQRCode").WithTags("Barcode");

        group.MapGet("/barcode/{id}", async (Guid id, int? size, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Barcode.GenerateBarcodeQuery(id, size ?? 8);
            var result = await mediator.Send(query);
            return result.IsSuccess 
                ? Results.File(result.Value.ImageData, result.Value.ContentType)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GenerateBarcode").WithTags("Barcode");

        group.MapGet("/label/{id}", async (Guid id, int? size, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Barcode.GeneratePrintLabelQuery(id, size ?? 10);
            var result = await mediator.Send(query);
            return result.IsSuccess 
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneratePrintLabel").WithTags("Barcode");

        group.MapGet("/lookup/{code}", async (string code, MediatR.IMediator mediator) =>
        {
            var query = new Asset.Features.Barcode.LookupAssetByCodeQuery(code);
            var result = await mediator.Send(query);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("LookupAssetByCode").WithTags("Barcode");

        return group;
    }
}
