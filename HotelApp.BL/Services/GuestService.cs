using HotelApp.BL.Base;
using HotelApp.BL.Dtos.Guest;
using HotelApp.BL.Interfaces;
using HotelApp.Domain.Guests;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Guest;
using HotelApp.Domain.Models.Result;

namespace HotelApp.BL.Services;

public class GuestService : BaseService<Guest, SaveGuestDto, UpdateGuestDto>, IGuestService
{
    private readonly IGuestRepository _guestRepository;

    public GuestService(IGuestRepository repository) : base(repository)
    {
        _guestRepository = repository;
    }

    public override Task<OperationResult> SaveAsync(SaveGuestDto dto)
    {
        var error = GuestRules.Validate(dto);
        if (error != null) return Task.FromResult(OperationResult.Fail(error));

        return _guestRepository.AddAsync(new GuestAdd
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            DocumentId = dto.DocumentId.Trim(),
            Email = dto.Email?.Trim(),
            Phone = dto.Phone?.Trim()
        });
    }

    public override Task<OperationResult> UpdateAsync(UpdateGuestDto dto)
    {
        var error = GuestRules.Validate(dto);
        if (error != null) return Task.FromResult(OperationResult.Fail(error));

        return _guestRepository.UpdateAsync(new GuestUpdate
        {
            Id = dto.Id,
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            DocumentId = dto.DocumentId.Trim(),
            Email = dto.Email?.Trim(),
            Phone = dto.Phone?.Trim()
        });
    }
}