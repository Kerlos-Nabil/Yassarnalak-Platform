using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;

namespace Yassarnalak.Infrastructure.Persistence.Seed;

public static class AdminSeeder
{
    private const string AdminRole = "Admin";

    /// <summary>
    /// Ensures the configured admin user exists (when <c>AdminSeed:*</c> is provided) and returns
    /// an active admin user ID if one is present in the database, preventing duplicate admin creation.
    /// </summary>
    public static async Task<string?> SeedAdminAsync(
        IIdentityService identity,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger logger,
        CancellationToken ct = default)
    {
        var adminEmail = configuration["AdminSeed:Email"];
        var adminPassword = configuration["AdminSeed:Password"];
        var adminFullName = configuration["AdminSeed:FullName"];

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var existingConfigured = await identity.FindByEmailAsync(adminEmail, ct);
            if (existingConfigured is null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = string.IsNullOrWhiteSpace(adminFullName) ? "System Admin" : adminFullName.Trim(),
                    EmailConfirmed = true,
                    IsActive = true,
                    Status = UserStatus.Active
                };

                await identity.CreateUserWithRoleAsync(adminUser, adminPassword, AdminRole, ct);
                return adminUser.Id;
            }

            if (!await userManager.IsInRoleAsync(existingConfigured, AdminRole))
            {
                if (!await roleManager.RoleExistsAsync(AdminRole))
                {
                    await EnsureIdentityRoleAsync(roleManager, AdminRole);
                }

                var addRoleResult = await userManager.AddToRoleAsync(existingConfigured, AdminRole);
                if (!addRoleResult.Succeeded)
                {
                    var errors = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to assign Admin role to existing user: {errors}");
                }
            }

            return existingConfigured.Id;
        }

        logger.LogInformation("AdminSeed:Email or AdminSeed:Password is not configured; checking for an existing admin.");

        if (await roleManager.RoleExistsAsync(AdminRole))
        {
            var existingAdmins = await userManager.GetUsersInRoleAsync(AdminRole);
            if (existingAdmins.Count > 0)
            {
                return existingAdmins[0].Id;
            }
        }

        return null;
    }

    private static async Task EnsureIdentityRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
    {
        var result = await roleManager.CreateAsync(new IdentityRole(roleName));
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to create role '{roleName}': {errors}");
        }
    }
}
