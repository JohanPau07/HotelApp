using HotelApp.BL.Interfaces;
using HotelApp.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HotelApp.BL.Dependencies;

public static class BlockDependency
{
    public static IServiceCollection AddBlockDependency(this IServiceCollection services)
    {
        services.AddScoped<IBlockService, BlockService>();
        return services;
    }
}