using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.RoomTypes;

public static class RoomTypeRules
{
    public static string? Validate(RoomTypeBase roomType)
    {
        if (string.IsNullOrWhiteSpace(roomType.Name))
            return "El nombre del tipo de habitación es obligatorio.";
        if (roomType.BaseRate <= 0)
            return "La tarifa base debe ser mayor que cero.";
        if (roomType.Capacity <= 0)
            return "La capacidad debe ser mayor que cero.";

        return null;
    }
}