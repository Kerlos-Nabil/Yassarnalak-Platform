using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Yassarnalak.Application.Interfaces;

namespace Yassarnalak.Infrastructure.Services.Development;

public static class DevelopmentFakesExtensions
{
    /// <summary>
    /// Registers development-only stand-ins. TryAdd means: if the real implementation is
    /// already registered, nothing happens, so the real one always wins.
    /// </summary>
    public static IServiceCollection AddDevelopmentFakes(this IServiceCollection services)
    {
        services.TryAddScoped<IFileStorageService, DevelopmentFileStorageService>();
        services.TryAddScoped<IChildAccessChecker, DevelopmentChildAccessChecker>();

        return services;
    }
}
