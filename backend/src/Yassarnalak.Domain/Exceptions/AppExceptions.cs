namespace Yassarnalak.Domain.Exceptions;

public abstract class AppException : Exception
{
    public int StatusCode { get; }

    protected AppException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}

public class ValidationException : AppException
{
    public IDictionary<string, string[]>? Errors { get; }

    public ValidationException(string message, IDictionary<string, string[]>? errors = null)
        : base(400, message)
    {
        Errors = errors;
    }
}

public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You are not authorized to perform this action.")
        : base(403, message)
    {
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(404, message)
    {
    }
}

public class ConflictException : AppException
{
    public ConflictException(string message) : base(409, message)
    {
    }
}
