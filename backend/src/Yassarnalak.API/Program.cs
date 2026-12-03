using Yassarnalak.API.Extensions;
using Yassarnalak.Application.Common;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Application.Services;
using Yassarnalak.Infrastructure.DependencyInjection;
using Yassarnalak.Infrastructure.Seeders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddControllers();



// Swagger Documentation
builder.Services.AddSwaggerServices();

var app = builder.Build();

await AdminSeeder.SeedAdminAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerConfiguration();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
