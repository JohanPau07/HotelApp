using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Hotel;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Infrastructure.Repositories;

public class HotelRepository : BaseRepository<Hotel>, IHotelRepository
{
    public HotelRepository(HotelDbContext context) : base(context) { }

    public async Task<OperationResult> AddAsync(HotelAdd model)
    {
        var hotel = new Hotel
        {
            Name = model.Name,
            Address = model.Address,
            IsActive = model.IsActive,
            Stars = model.Stars,
            Description = model.Description,
            Services = model.Services
        };
        _context.Hotels.Add(hotel);
        return await SaveAsync("Hotel creado", hotel);
    }

    public Task<OperationResult> UpdateAsync(HotelUpdate model)
    {
        return UpdateEntityAsync(model.Id, "Hotel no encontrado", "Hotel actualizado", hotel =>
        {
            hotel.Name = model.Name;
            hotel.Address = model.Address;
            hotel.IsActive = model.IsActive;
            hotel.Stars = model.Stars;
            hotel.Description = model.Description;
            hotel.Services = model.Services;
        });
    }
}