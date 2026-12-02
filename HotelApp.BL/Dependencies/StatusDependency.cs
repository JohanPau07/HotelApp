using HotelApp.BL.Interfaces;
using HotelApp.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HotelApp.BL.Dependencies;

public static class StatusDependency
{
    public static IServiceCollection AddStatusDependency(this IServiceCollection services)
    {
        services.AddScoped<IStatusService, StatusService>();
        return services;
    }
}