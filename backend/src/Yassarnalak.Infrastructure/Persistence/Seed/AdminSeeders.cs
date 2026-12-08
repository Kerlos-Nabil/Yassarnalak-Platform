using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Infrastructure.Persistence.Seed;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(AdminSeeder));

        const string adminRole = "Admin";
        var adminEmail = configuration["AdminSeed:Email"];
        var adminPassword = configuration["AdminSeed:Password"];
        var adminFullName = configuration["AdminSeed:FullName"];

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogInformation("Skipping admin user seeding because AdminSeed:Email or AdminSeed:Password is not configured.");
            return;
        }

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roleManager.RoleExistsAsync(adminRole))
        {
            EnsureSuccess(await roleManager.CreateAsync(new IdentityRole(adminRole)), "create Admin role");
        }

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin is null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = string.IsNullOrWhiteSpace(adminFullName) ? "System Admin" : adminFullName.Trim(),
                EmailConfirmed = true
            };

            EnsureSuccess(await userManager.CreateAsync(adminUser, adminPassword), "create seeded admin user");
            EnsureSuccess(await userManager.AddToRoleAsync(adminUser, adminRole), "assign Admin role to seeded user");
        }
        else if (!await userManager.IsInRoleAsync(existingAdmin, adminRole))
        {
            EnsureSuccess(await userManager.AddToRoleAsync(existingAdmin, adminRole), "assign Admin role to existing user");
        }
    }

    private static void EnsureSuccess(IdentityResult result, string operation)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join("; ", result.Errors.Select(e => e.Description));
        throw new InvalidOperationException($"Failed to {operation}: {errors}");
    }
}