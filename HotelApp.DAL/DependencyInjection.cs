using HotelApp.DAL.Adapters;
using HotelApp.DAL.Data;
using HotelApp.Domain.Ports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HotelApp.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDAL(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<HotelDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("HotelDb")));

        // Adaptadores de los puertos del dominio (hexagonal)
        services.AddScoped<IRoomCatalog, EfRoomCatalog>();
        services.AddScoped<IReservationStore, EfReservationStore>();
        return services;
    }
}