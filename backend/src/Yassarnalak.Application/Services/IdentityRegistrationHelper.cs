using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Services;

internal static class IdentityRegistrationHelper
{
    public static void ValidateRequiredCredentials(string? fullName, string? email, string? password)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainValidationException("Full name is required.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainValidationException("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new DomainValidationException("Password is required.");
        }
    }

    public static void ValidateExperienceYears(short? experienceYears)
    {
        if (experienceYears is < 0)
        {
            throw new DomainValidationException("Experience years cannot be negative.");
        }
    }
}
