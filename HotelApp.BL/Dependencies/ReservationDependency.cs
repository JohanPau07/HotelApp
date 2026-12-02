using HotelApp.BL.Interfaces;
using HotelApp.BL.Services;
using HotelApp.Domain.Ports;
using HotelApp.Domain.Reservations;
using Microsoft.Extensions.DependencyInjection;

namespace HotelApp.BL.Dependencies;

public static class ReservationDependency
{
    public static IServiceCollection AddReservationDependency(this IServiceCollection services)
    {

        // Reglas de negocio (núcleo). Los puertos IRoomCatalog e IReservationStore
        // los implementan los adaptadores de EF registrados en AddInfrastructure.

        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<ReservationPolicy>();

        services.AddScoped<IReservationService, ReservationService>();
        return services;
    }
}