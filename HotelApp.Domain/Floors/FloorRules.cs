using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Floors;

public static class FloorRules
{
    public static string? Validate(FloorBase floor)
    {
        if (floor.HotelId == Guid.Empty)
            return "El hotel del piso es obligatorio.";
        if (floor.Number <= 0)
            return "El número de piso debe ser mayor que cero.";

        return null;
    }

    // RN: el bloque del piso debe pertenecer al mismo hotel del piso
    public static string? ValidateBlockBelongsToHotel(Guid blockHotelId, Guid floorHotelId)
    {
        if (blockHotelId != floorHotelId)
            return "El bloque no pertenece al hotel seleccionado.";

        return null;
    }

    public static string DuplicateMessage(int number, bool hasBlock)
    {
        var place = hasBlock ? "en ese bloque" : "en ese hotel (sin bloque)";
        return $"Ya existe un piso {number} activo {place}. Usa otro número o desactiva el piso existente.";
    }
}