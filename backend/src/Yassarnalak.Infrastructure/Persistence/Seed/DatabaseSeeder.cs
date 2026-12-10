using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    /// <summary>Runs all startup seeders within a single DI scope.</summary>
    public static async Task SeedDatabaseAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var db = sp.GetRequiredService<ApplicationDbContext>();
        var identity = sp.GetRequiredService<IIdentityService>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = sp.GetRequiredService<IConfiguration>();
        var loggerFactory = sp.GetRequiredService<ILoggerFactory>();

        var adminId = await AdminSeeder.SeedAdminAsync(
            identity,
            roleManager,
            userManager,
            configuration,
            loggerFactory.CreateLogger(typeof(AdminSeeder)),
            ct);

        await TemplateSeeder.SeedAsync(db, ct);

        await DemoDataSeeder.SeedAsync(
            db,
            identity,
            userManager,
            loggerFactory.CreateLogger(typeof(DemoDataSeeder)),
            adminId,
            ct);
    }
}
