using Microsoft.AspNetCore.Identity;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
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

    public static async Task CreateUserWithRoleAsync(
        IApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationUser user,
        string? password,
        string roleName,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var createResult = password is null
            ? await userManager.CreateAsync(user)
            : await userManager.CreateAsync(user, password);

        EnsureIdentitySuccess(createResult, "User registration failed");

        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            EnsureIdentitySuccess(roleResult, $"Failed to create role '{roleName}'");
        }

        var addRoleResult = await userManager.AddToRoleAsync(user, roleName);
        EnsureIdentitySuccess(addRoleResult, $"Failed to assign role '{roleName}'");

        await transaction.CommitAsync(cancellationToken);
    }

    private static void EnsureIdentitySuccess(IdentityResult result, string prefix)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
        if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
        {
            throw new ConflictException($"{prefix}: {errors}");
        }

        throw new DomainValidationException($"{prefix}: {errors}");
    }
}
