using HotelApp.BL.Interfaces;
using HotelApp.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HotelApp.BL.Dependencies;

public static class HotelDependency
{
    public static IServiceCollection AddHotelDependency(this IServiceCollection services)
    {
        services.AddScoped<IHotelService, HotelService>();
        return services;
    }
}