using Microsoft.Extensions.DependencyInjection;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    /// <summary>Runs every seeder. Other members add their own seeders here (admin, badges, ...).</summary>
    public static async Task SeedDatabaseAsync(this IServiceProvider services)
    {
        await AdminSeeder.SeedAdminAsync(services);

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await TemplateSeeder.SeedAsync(db);

        await DemoDataSeeder.SeedAsync(services);
    }
}
