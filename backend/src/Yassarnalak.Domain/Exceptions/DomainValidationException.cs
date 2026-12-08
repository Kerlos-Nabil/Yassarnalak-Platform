namespace Yassarnalak.Domain.Exceptions;

/// <summary>
/// Invalid input or a violated business rule. Mapped to HTTP 400 by GlobalExceptionMiddleware
/// because it is an AppException.
/// </summary>
public class DomainValidationException : AppException
{
    public DomainValidationException(string message)
        : base(400, message)
    {
    }
}
