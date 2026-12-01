
using Microsoft.Extensions.DependencyInjection;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Application.Services;

namespace Yassarnalak.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IParentService, ParentService>();
        services.AddScoped<ISpecialistService, SpecialistService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProfessionalService, ProfessionalService>();
        services.AddScoped<IChildService, ChildService>();

        return services;
    }
}