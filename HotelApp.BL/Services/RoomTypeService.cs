using HotelApp.BL.Base;
using HotelApp.BL.Dtos.RoomType;
using HotelApp.BL.Interfaces;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Base;
using HotelApp.Domain.Models.Objects.RoomType;
using HotelApp.Domain.Models.Result;

namespace HotelApp.BL.Services;

public class RoomTypeService : BaseService<RoomType, SaveRoomTypeDto, UpdateRoomTypeDto>, IRoomTypeService
{
    private readonly IRoomTypeRepository _roomTypeRepository;

    public RoomTypeService(IRoomTypeRepository repository) : base(repository)
    {
        _roomTypeRepository = repository;
    }

    public override Task<OperationResult> SaveAsync(SaveRoomTypeDto dto)
    {
        var error = Validate(dto);
        if (error != null) return Task.FromResult(error);

        return _roomTypeRepository.AddAsync(new RoomTypeAdd
        {
            Name = dto.Name.Trim(),
            BaseRate = dto.BaseRate,
            Capacity = dto.Capacity

        });
    }

    public override Task<OperationResult> UpdateAsync(UpdateRoomTypeDto dto)
    {
        var error = Validate(dto);
        if (error != null) return Task.FromResult(error);

        return _roomTypeRepository.UpdateAsync(new RoomTypeUpdate
        {
            Id = dto.Id,
            Name = dto.Name.Trim(),
            BaseRate = dto.BaseRate,
            Capacity = dto.Capacity

        });
    }

    private static OperationResult? Validate(RoomTypeBase dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return OperationResult.Fail("El nombre del tipo de habitación es obligatorio.");
        if (dto.BaseRate <= 0)
            return OperationResult.Fail("La tarifa base debe ser mayor que cero.");
        if (dto.Capacity <= 0)
            return OperationResult.Fail("La capacidad debe ser mayor que cero.");
        return null;
    }
}