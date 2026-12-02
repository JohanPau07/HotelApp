using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Blocks;

public static class BlockRules
{
    public static string? Validate(BlockBase block)
    {
        if (block.HotelId == Guid.Empty)
            return "El hotel del bloque es obligatorio.";
        if (string.IsNullOrWhiteSpace(block.Name))
            return "El nombre del bloque es obligatorio.";

        return null;
    }

    public static string DuplicateMessage(string name)
    {
        return $"Ya existe un bloque llamado '{name}' activo en ese hotel. Usa otro nombre o desactiva el bloque existente.";
    }
}