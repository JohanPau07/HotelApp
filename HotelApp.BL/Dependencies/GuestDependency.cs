using HotelApp.BL.Interfaces;
using HotelApp.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HotelApp.BL.Dependencies;

public static class GuestDependency
{
    public static IServiceCollection AddGuestDependency(this IServiceCollection services)
    {
        services.AddScoped<IGuestService, GuestService>();
        return services;
    }
}