using HotelApp.BL.Base;
using HotelApp.BL.Dtos.Floor;
using HotelApp.BL.Interfaces;
using HotelApp.Domain.Floors;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models;
using HotelApp.Domain.Models.Base;
using HotelApp.Domain.Models.Objects.Floor;
using HotelApp.Domain.Models.Result;

namespace HotelApp.BL.Services;

public class FloorService : BaseService<Floor, SaveFloorDto, UpdateFloorDto>, IFloorService
{
    private readonly IFloorRepository _floorRepository;
    private readonly IBlockRepository _blockRepository;

    public FloorService(IFloorRepository repository, IBlockRepository blockRepository) : base(repository)
    {
        _floorRepository = repository;
        _blockRepository = blockRepository;
    }

    public override async Task<OperationResult> SaveAsync(SaveFloorDto dto)
    {
        var error = FloorRules.Validate(dto);
        if (error != null) return OperationResult.Fail(error);

        var blockError = await ValidateBlockAsync(dto);
        if (blockError != null) return blockError;

        var duplicateError = await ValidateDuplicateAsync(dto, null);
        if (duplicateError != null) return duplicateError;

        return await _floorRepository.AddAsync(new FloorAdd
        {
            HotelId = dto.HotelId,
            BlockId = dto.BlockId,
            Number = dto.Number,
            IsActive = dto.IsActive
        });
    }

    public override async Task<OperationResult> UpdateAsync(UpdateFloorDto dto)
    {
        var error = FloorRules.Validate(dto);
        if (error != null) return OperationResult.Fail(error);

        var blockError = await ValidateBlockAsync(dto);
        if (blockError != null) return blockError;

        var duplicateError = await ValidateDuplicateAsync(dto, dto.Id);
        if (duplicateError != null) return duplicateError;

        return await _floorRepository.UpdateAsync(new FloorUpdate
        {
            Id = dto.Id,
            HotelId = dto.HotelId,
            BlockId = dto.BlockId,
            Number = dto.Number,
            IsActive = dto.IsActive
        });
    }

    // RN: el bloque del piso debe existir y pertenecer al mismo hotel del piso
    private async Task<OperationResult?> ValidateBlockAsync(FloorBase dto)
    {
        if (dto.BlockId is null) return null;

        var blockResult = await _blockRepository.GetByIdAsync(dto.BlockId.Value);
        if (!blockResult.Success || blockResult.Data is not Block block)
            return OperationResult.Fail("El bloque seleccionado no existe.");

        var error = FloorRules.ValidateBlockBelongsToHotel(block.HotelId, dto.HotelId);
        if (error != null) return OperationResult.Fail(error);

        return null;
    }

    // RN: no puede haber dos pisos activos con el mismo número en el mismo hotel y bloque
    private async Task<OperationResult?> ValidateDuplicateAsync(FloorBase dto, Guid? excludeId)
    {
        if (!dto.IsActive) return null;

        var exists = await _floorRepository.ExistsActiveAsync(dto.HotelId, dto.BlockId, dto.Number, excludeId);
        if (!exists) return null;

        return OperationResult.Fail(FloorRules.DuplicateMessage(dto.Number, dto.BlockId is not null));
    }
}