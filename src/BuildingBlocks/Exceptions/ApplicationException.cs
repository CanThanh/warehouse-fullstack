namespace BuildingBlocks.Exceptions;

/// <summary>
/// Base application exception
/// </summary>
public abstract class ApplicationException : Exception
{
    protected ApplicationException(string message) : base(message)
    {
    }
}

/// <summary>
/// Not found exception
/// </summary>
public class NotFoundException : ApplicationException
{
    public NotFoundException(string name, object key)
        : base($"Entity \"{name}\" ({key}) was not found.")
    {
    }
}

/// <summary>
/// Validation exception
/// </summary>
public class ValidationException : ApplicationException
{
    public Dictionary<string, string[]> Errors { get; }

    public ValidationException(Dictionary<string, string[]> errors)
        : base("One or more validation failures have occurred.")
    {
        Errors = errors;
    }
}

/// <summary>
/// Unauthorized exception
/// </summary>
public class UnauthorizedException : ApplicationException
{
    public UnauthorizedException(string message = "Unauthorized access")
        : base(message)
    {
    }
}

/// <summary>
/// Forbidden exception
/// </summary>
public class ForbiddenException : ApplicationException
{
    public ForbiddenException(string message = "Access forbidden")
        : base(message)
    {
    }
}

/// <summary>
/// Conflict exception
/// </summary>
public class ConflictException : ApplicationException
{
    public ConflictException(string message)
        : base(message)
    {
    }
}
