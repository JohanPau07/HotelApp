namespace HotelApp.Domain.Reservations;

public static class ReservationRules
{
    // Titular y datos de la estadía
    public static string? ValidateRequest(ReservationRequest request)
    {
        if (request.GuestId == Guid.Empty)
            return "El huésped titular es obligatorio.";

        return ValidateStay(request);
    }

    // Datos de la estadía, sin el titular
    public static string? ValidateStay(ReservationRequest request)
    {
        if (request.RoomId == Guid.Empty)
            return "La habitación es obligatoria.";
        if (request.CheckOut <= request.CheckIn)
            return "La fecha de salida debe ser posterior a la de entrada.";
        if (request.GuestCount <= 0)
            return "La cantidad de huéspedes debe ser mayor que cero.";
        if (!ReservationStatus.IsValid(request.Status))
            return "El estado de la reserva no es válido.";

        return null;
    }

    public static string? ValidateNotInPast(DateOnly checkIn, DateOnly today)
    {
        if (checkIn < today)
            return "No se pueden hacer reservas en fechas pasadas. Elige la fecha de hoy o una fecha futura.";

        return null;
    }

    public static string? ValidateCapacity(RoomInfo room, int guestCount)
    {
        if (guestCount > room.Capacity)
            return $"La habitación {room.Number} permite máximo {room.Capacity} personas y se indicaron {guestCount}. " +
                   "Elige una habitación con mayor capacidad o divide el grupo en más de una habitación.";

        return null;
    }

    // Antes esta regla estaba escrita en LINQ dentro del repositorio de EF
    public static string? ValidateAvailability(
        DateOnly checkIn, DateOnly checkOut, IEnumerable<StayRecord> existingStays, Guid? excludeId = null)
    {
        var overlaps = existingStays.Any(s =>
            s.Status != ReservationStatus.Cancelled
            && (excludeId is null || s.Id != excludeId)
            && Overlaps(checkIn, checkOut, s.CheckIn, s.CheckOut));

        if (overlaps)
            return "La habitación ya está reservada en esas fechas. Elige otras fechas u otra habitación.";

        return null;
    }

    // El día de salida de una estadía sí puede ser el día de entrada de la siguiente
    public static bool Overlaps(DateOnly checkInA, DateOnly checkOutA, DateOnly checkInB, DateOnly checkOutB)
        => checkInB < checkOutA && checkInA < checkOutB;

    public static int Nights(DateOnly checkIn, DateOnly checkOut) => checkOut.DayNumber - checkIn.DayNumber;

    // Noches por la tarifa de la habitación
    public static decimal CalculateTotal(RoomInfo room, DateOnly checkIn, DateOnly checkOut)
        => Nights(checkIn, checkOut) * room.Rate;
}