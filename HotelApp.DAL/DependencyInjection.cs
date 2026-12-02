using HotelApp.Infrastructure.Adapters;
using HotelApp.Infrastructure.Data;
using HotelApp.Infrastructure.Repositories;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Ports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HotelApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HotelDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("HotelDb")));

        // Repositorios (implementaciones de las interfaces del dominio)
        services.AddScoped<IHotelRepository, HotelRepository>();
        services.AddScoped<IBlockRepository, BlockRepository>();
        services.AddScoped<IFloorRepository, FloorRepository>();
        services.AddScoped<IRoomTypeRepository, RoomTypeRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IGuestRepository, GuestRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IStatusRepository, StatusRepository>();

        // Adaptadores de los puertos del dominio 
        services.AddScoped<IRoomCatalog, EfRoomCatalog>();
        services.AddScoped<IReservationStore, EfReservationStore>();
        return services;
    }
}