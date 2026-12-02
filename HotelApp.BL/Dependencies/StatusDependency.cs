using HotelApp.BL.Interfaces;
using HotelApp.BL.Services;
using HotelApp.Domain.Interfaces;
using HotelApp.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace HotelApp.BL.Dependencies;

public static class StatusDependency
{
    public static IServiceCollection AddStatusDependency(this IServiceCollection services)
    {
        services.AddScoped<IStatusRepository, StatusRepository>();
        services.AddScoped<IStatusService, StatusService>();
        return services;
    }
}