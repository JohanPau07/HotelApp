using HotelApp.BL.Interfaces;
using HotelApp.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HotelApp.BL.Dependencies;

public static class FloorDependency
{
    public static IServiceCollection AddFloorDependency(this IServiceCollection services)
    {
        services.AddScoped<IFloorService, FloorService>();
        return services;
    }
}