using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Rooms;

public static class RoomRules
{
    private const int MaxDescriptionLength = 500;

    public static string? Validate(RoomBase room)
    {
        if (room.FloorId == Guid.Empty)
            return "El piso de la habitación es obligatorio.";
        if (room.RoomTypeId == Guid.Empty)
            return "El tipo de habitación es obligatorio.";
        if (string.IsNullOrWhiteSpace(room.Number))
            return "El número de habitación es obligatorio.";
        if (room.Capacity <= 0)
            return "La capacidad debe ser mayor que cero.";
        if (room.Rate <= 0)
            return "La tarifa debe ser mayor que cero.";
        if (!RoomStatus.IsValid(room.Status))
            return "El estado de la habitación no es válido.";
        if (room.Description is { Length: > MaxDescriptionLength })
            return "La descripción de la habitación no puede superar los 500 caracteres.";

        return null;
    }

    public static string DuplicateMessage(string number)
    {
        return $"La habitación {number} ya existe en este piso. Usa otro número o desactiva la habitación existente.";
    }
}