using HotelApp.BL.Base;
using HotelApp.BL.Dtos.RoomType;
using HotelApp.BL.Interfaces;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Objects.RoomType;
using HotelApp.Domain.Models.Result;
using HotelApp.Domain.RoomTypes;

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
        var error = RoomTypeRules.Validate(dto);
        if (error != null) return Task.FromResult(OperationResult.Fail(error));

        return _roomTypeRepository.AddAsync(new RoomTypeAdd
        {
            Name = dto.Name.Trim(),
            BaseRate = dto.BaseRate,
            Capacity = dto.Capacity
        });
    }

    public override Task<OperationResult> UpdateAsync(UpdateRoomTypeDto dto)
    {
        var error = RoomTypeRules.Validate(dto);
        if (error != null) return Task.FromResult(OperationResult.Fail(error));

        return _roomTypeRepository.UpdateAsync(new RoomTypeUpdate
        {
            Id = dto.Id,
            Name = dto.Name.Trim(),
            BaseRate = dto.BaseRate,
            Capacity = dto.Capacity
        });
    }
}