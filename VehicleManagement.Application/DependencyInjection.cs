using Microsoft.Extensions.DependencyInjection;
using VehicleManagement.Application.Services;

namespace VehicleManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<VehicleService>();
        services.AddScoped<MaterialService>();
        services.AddScoped<EmployeeService>();
        services.AddScoped<CompanyService>();
        services.AddScoped<ProjectService>();
        services.AddScoped<TripService>();
        return services;
    }
}
