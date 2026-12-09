using Microsoft.Extensions.DependencyInjection;
using Yassarnalak.Application.Features.Bookings;
using Yassarnalak.Application.Features.Assignments;
using Yassarnalak.Application.Features.Community;
using Yassarnalak.Application.Features.Exercises;
using Yassarnalak.Application.Features.Leaderboard;
using Yassarnalak.Application.Features.Notifications;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Application.Services;

namespace Yassarnalak.Application.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IParentService, ParentService>();
        services.AddScoped<ISpecialistService, SpecialistService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IChildService, ChildService>();
        services.AddScoped<IAdminService, AdminService>();

        services.AddScoped<IExerciseTemplateService, ExerciseTemplateService>();
        services.AddScoped<ICommunityQuestionService, CommunityQuestionService>();
        services.AddScoped<IExerciseService, ExerciseService>();
        services.AddScoped<IDoctorDirectoryService, DoctorDirectoryService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IAssignmentService, AssignmentService>();
        services.AddScoped<ILeaderboardService, LeaderboardService>();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}
