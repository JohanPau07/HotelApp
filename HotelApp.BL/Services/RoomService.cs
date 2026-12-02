using HotelApp.BL.Base;
using HotelApp.BL.Dtos.Room;
using HotelApp.BL.Interfaces;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Base;
using HotelApp.Domain.Models.Objects.Room;
using HotelApp.Domain.Models.Result;
using HotelApp.Domain.Rooms;

namespace HotelApp.BL.Services;

public class RoomService : BaseService<Room, SaveRoomDto, UpdateRoomDto>, IRoomService
{
    private readonly IRoomRepository _roomRepository;

    public RoomService(IRoomRepository repository) : base(repository)
    {
        _roomRepository = repository;
    }

    public override async Task<OperationResult> SaveAsync(SaveRoomDto dto)
    {
        var error = RoomRules.Validate(dto);
        if (error != null) return OperationResult.Fail(error);

        var duplicateError = await ValidateDuplicateAsync(dto, null);
        if (duplicateError != null) return duplicateError;

        return await _roomRepository.AddAsync(new RoomAdd
        {
            FloorId = dto.FloorId,
            RoomTypeId = dto.RoomTypeId,
            Number = dto.Number.Trim(),
            Capacity = dto.Capacity,
            Rate = dto.Rate,
            Status = dto.Status,
            IsActive = dto.IsActive,
            Description = dto.Description?.Trim()
        });
    }

    public override async Task<OperationResult> UpdateAsync(UpdateRoomDto dto)
    {
        var error = RoomRules.Validate(dto);
        if (error != null) return OperationResult.Fail(error);

        var duplicateError = await ValidateDuplicateAsync(dto, dto.Id);
        if (duplicateError != null) return duplicateError;

        return await _roomRepository.UpdateAsync(new RoomUpdate
        {
            Id = dto.Id,
            FloorId = dto.FloorId,
            RoomTypeId = dto.RoomTypeId,
            Number = dto.Number.Trim(),
            Capacity = dto.Capacity,
            Rate = dto.Rate,
            Status = dto.Status,
            IsActive = dto.IsActive,
            Description = dto.Description?.Trim()
        });
    }

    public async Task<List<Room>> GetBookableRoomsAsync()
    {
        var result = await GetAllAsync();
        if (!result.Success)
        {
            return new List<Room>();
        }

        var rooms = result.Data as List<Room> ?? new List<Room>();
        return rooms
            .Where(r => r.IsActive && RoomStatus.IsBookable(r.Status))
            .ToList();
    }

    // RN: no puede haber dos habitaciones activas con el mismo número en el mismo piso
    private async Task<OperationResult?> ValidateDuplicateAsync(RoomBase dto, Guid? excludeId)
    {
        if (!dto.IsActive) return null;

        var number = dto.Number.Trim();
        var exists = await _roomRepository.ExistsActiveAsync(dto.FloorId, number, excludeId);
        if (!exists) return null;

        return OperationResult.Fail(RoomRules.DuplicateMessage(number));
    }
}