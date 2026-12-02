using HotelApp.BL.Base;
using HotelApp.BL.Dtos.Hotel;
using HotelApp.BL.Interfaces;
using HotelApp.Domain.Hotels;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.Hotel;
using HotelApp.Domain.Models.Result;

namespace HotelApp.BL.Services;

public class HotelService : BaseService<Hotel, SaveHotelDto, UpdateHotelDto>, IHotelService
{
    private readonly IHotelRepository _hotelRepository;

    public HotelService(IHotelRepository repository) : base(repository)
    {
        _hotelRepository = repository;
    }

    public override async Task<OperationResult> SaveAsync(SaveHotelDto dto)
    {
        var error = HotelRules.Validate(dto);
        if (error != null) return OperationResult.Fail(error);

        return await _hotelRepository.AddAsync(new HotelAdd
        {
            Name = dto.Name.Trim(),
            Address = dto.Address.Trim(),
            IsActive = dto.IsActive,
            Stars = dto.Stars,
            Description = dto.Description?.Trim(),
            Services = dto.Services?.Trim()
        });
    }

    public override async Task<OperationResult> UpdateAsync(UpdateHotelDto dto)
    {
        var error = HotelRules.Validate(dto);
        if (error != null) return OperationResult.Fail(error);

        return await _hotelRepository.UpdateAsync(new HotelUpdate
        {
            Id = dto.Id,
            Name = dto.Name.Trim(),
            Address = dto.Address.Trim(),
            IsActive = dto.IsActive,
            Stars = dto.Stars,
            Description = dto.Description?.Trim(),
            Services = dto.Services?.Trim()
        });
    }
}