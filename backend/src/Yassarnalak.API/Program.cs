
//using Microsoft.AspNetCore.Mvc;
//using Yassarnalak.API.Extensions;
//using Yassarnalak.API.Middleware;
//using Yassarnalak.Application.Common;
//using Yassarnalak.Application.Common.Models;
//using Yassarnalak.Infrastructure.Seeders;
//using Yassarnalak.Application.Interfaces;
//using Yassarnalak.Application.Services;

//using Yassarnalak.Infrastructure.DependencyInjection;
//using Yassarnalak.Infrastructure.Persistence.Seed;
//using Yassarnalak.Infrastructure.Services.Development;


//var builder = WebApplication.CreateBuilder(args);

//// Test Configuration
//Console.WriteLine("==================================");
//Console.WriteLine("Content Root: " + builder.Environment.ContentRootPath);

//var appSettingsPath = Path.Combine(
//    builder.Environment.ContentRootPath,
//    "appsettings.json"
//);

//Console.WriteLine("Appsettings Exists: " + File.Exists(appSettingsPath));

//var connectionString =
//    builder.Configuration.GetConnectionString("DefaultConnection");

//Console.WriteLine(
//    "Connection String Found: " +
//    !string.IsNullOrWhiteSpace(connectionString)
//);

//Console.WriteLine("==================================");

//// Add services to the container.
//builder.Services.AddApplicationServices();
//builder.Services.AddInfrastructureServices(builder.Configuration);
//<<<<<<< HEAD
//builder.Services.AddScoped<IAdminService, AdminService>();
//builder.Services.AddControllers();
//builder.Services.AddDataProtection();



//// Development-only stand-ins for services other members still have to deliver.
//// Real implementations registered anywhere take priority (TryAdd).
//if (builder.Environment.IsDevelopment())
//{
//    builder.Services.AddDevelopmentFakes();
//}
//builder.Services.AddScoped<IAdminService, AdminService>();
//builder.Services.AddControllers();

//=======
//builder.Services.AddDataProtection();
//>>>>>>> feature/auth-integration

//// CORS Configuration
//var allowedOrigins = builder.Configuration
//    .GetSection("Cors:AllowedOrigins")
//    .Get<string[]>()
//    ?? [
//        "http://localhost:5177",
//        "http://127.0.0.1:5177",
//        "http://localhost:5173",
//        "http://127.0.0.1:5173"
//    ];

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("Frontend", policy =>
//    {
//        policy
//            .WithOrigins(allowedOrigins)
//            .AllowAnyHeader()
//            .AllowAnyMethod();
//    });
//});

//builder.Services.AddControllers()
//    .ConfigureApiBehaviorOptions(options =>
//    {
//        options.InvalidModelStateResponseFactory = context =>
//        {
//            var errors = context.ModelState
//                .Where(kvp => kvp.Value?.Errors.Count > 0)
//                .ToDictionary(
//                    kvp => string.IsNullOrEmpty(kvp.Key)
//                        ? "request"
//                        : char.ToLowerInvariant(kvp.Key[0]) + kvp.Key[1..],
//                    kvp => kvp.Value!.Errors.Select(e =>
//                        string.IsNullOrWhiteSpace(e.ErrorMessage)
//                            ? "Invalid value."
//                            : e.ErrorMessage).ToArray());

//            return new BadRequestObjectResult(
//                ApiResponse<object>.Fail("Validation failed.", errors));
//        };
//    })
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.Converters.Add(
//            new System.Text.Json.Serialization.JsonStringEnumConverter(
//                System.Text.Json.JsonNamingPolicy.CamelCase));
//    });

//// Swagger Documentation
//builder.Services.AddSwaggerServices();

//var app = builder.Build();

//await AdminSeeder.SeedAdminAsync(app.Services);

//// Configure the HTTP request pipeline.
//app.UseMiddleware<GlobalExceptionMiddleware>();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwaggerConfiguration();
//}

//app.UseHttpsRedirection();

//app.UseRouting();

//app.UseCors("Frontend");

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//// Seed starter exercise templates
//await app.Services.SeedDatabaseAsync();

//app.Run();

using Microsoft.AspNetCore.Mvc;
using Yassarnalak.API.Extensions;
using Yassarnalak.API.Middleware;
using Yassarnalak.Application.Common;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Infrastructure.Seeders;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Application.Services;
using Yassarnalak.Infrastructure.DependencyInjection;
using Yassarnalak.Infrastructure.Persistence.Seed;
using Yassarnalak.Infrastructure.Services.Development;

var builder = WebApplication.CreateBuilder(args);

// Test Configuration
Console.WriteLine("==================================");
Console.WriteLine("Content Root: " + builder.Environment.ContentRootPath);

var appSettingsPath = Path.Combine(
    builder.Environment.ContentRootPath,
    "appsettings.json"
);

Console.WriteLine("Appsettings Exists: " + File.Exists(appSettingsPath));

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

Console.WriteLine(
    "Connection String Found: " +
    !string.IsNullOrWhiteSpace(connectionString)
);

Console.WriteLine("==================================");

// Add services to the container.
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddScoped<IAdminService, AdminService>();

builder.Services.AddDataProtection();

// Development-only stand-ins for services other members still have to deliver.
// Real implementations registered anywhere take priority (TryAdd).
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDevelopmentFakes();
}

// CORS Configuration
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? [
        "http://localhost:5177",
        "http://127.0.0.1:5177",
        "http://localhost:5173",
        "http://127.0.0.1:5173"
    ];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(kvp => kvp.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => string.IsNullOrEmpty(kvp.Key)
                        ? "request"
                        : char.ToLowerInvariant(kvp.Key[0]) + kvp.Key[1..],
                    kvp => kvp.Value!.Errors.Select(e =>
                        string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? "Invalid value."
                            : e.ErrorMessage).ToArray());

            return new BadRequestObjectResult(
                ApiResponse<object>.Fail("Validation failed.", errors));
        };
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter(
                System.Text.Json.JsonNamingPolicy.CamelCase));
    });

// Swagger Documentation
builder.Services.AddSwaggerServices();

var app = builder.Build();

await AdminSeeder.SeedAdminAsync(app.Services);

// Configure the HTTP request pipeline.
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerConfiguration();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed starter exercise templates
await app.Services.SeedDatabaseAsync();

app.Run();



