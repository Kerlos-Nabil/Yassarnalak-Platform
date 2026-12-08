using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Yassarnalak.Infrastructure.Persistence.Context;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    private const string FallbackConnectionString =
        "Server=.;Database=Yassarnalak;Integrated Security=True;TrustServerCertificate=True;";

    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(ResolveConnectionString());
        return new ApplicationDbContext(optionsBuilder.Options);
    }

    private static string ResolveConnectionString()
    {
        var cwd = Directory.GetCurrentDirectory();
        string[] candidates =
        [
            Path.Combine(cwd, "appsettings.Development.json"),
            Path.Combine(cwd, "appsettings.json"),
            Path.Combine(cwd, "..", "Yassarnalak.API", "appsettings.Development.json"),
            Path.Combine(cwd, "..", "Yassarnalak.API", "appsettings.json"),
            Path.Combine(cwd, "backend", "src", "Yassarnalak.API", "appsettings.Development.json"),
            Path.Combine(cwd, "backend", "src", "Yassarnalak.API", "appsettings.json")
        ];

        foreach (var path in candidates)
        {
            if (!File.Exists(path))
            {
                continue;
            }

            using var stream = File.OpenRead(path);
            using var doc = JsonDocument.Parse(stream);
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                cs.TryGetProperty("DefaultConnection", out var defaultConn) &&
                defaultConn.GetString() is { Length: > 0 } value)
            {
                return value;
            }
        }

        return FallbackConnectionString;
    }
}
