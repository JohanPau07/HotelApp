using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Guest;
using HotelApp.Domain.Models.Result;

namespace HotelApp.Infrastructure.Repositories;

public class GuestRepository : BaseRepository<Guest>, IGuestRepository
{
    public GuestRepository(HotelDbContext context) : base(context) { }

    public async Task<OperationResult> AddAsync(GuestAdd model)
    {
        var guest = new Guest
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            DocumentId = model.DocumentId,
            Email = model.Email,
            Phone = model.Phone
        };
        _context.Guests.Add(guest);
        return await SaveAsync("Huésped creado", guest);
    }

    public Task<OperationResult> UpdateAsync(GuestUpdate model)
    {
        return UpdateEntityAsync(model.Id, "Huésped no encontrado", "Huésped actualizado", guest =>
        {
            guest.FirstName = model.FirstName;
            guest.LastName = model.LastName;
            guest.DocumentId = model.DocumentId;
            guest.Email = model.Email;
            guest.Phone = model.Phone;
        });
    }
}