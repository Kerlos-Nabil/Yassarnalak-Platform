namespace Yassarnalak.Domain.Exceptions;

/// <summary>Invalid input or a violated business rule. Mapped to HTTP 400.</summary>
public class DomainValidationException : Exception
{
    public DomainValidationException(string message)
        : base(message)
    {
    }
}
