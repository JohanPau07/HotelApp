namespace HotelApp.Domain.Reservations;

public sealed record RoomInfo(Guid Id, string Number, int Capacity, decimal Rate);

public sealed record ReservationRequest(
    Guid RoomId,
    Guid GuestId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int GuestCount,
    byte Status);

public sealed record StayRecord(Guid Id, DateOnly CheckIn, DateOnly CheckOut, byte Status);

public sealed record CurrentReservation(byte Status, decimal TotalPrice);

public sealed record PolicyOutcome(string? Error, decimal TotalPrice)
{
    public bool IsValid
    {
        get { return Error is null; }
    }

    public static PolicyOutcome Fail(string error)
    {
        return new PolicyOutcome(error, 0);
    }

    public static PolicyOutcome Ok(decimal totalPrice)
    {
        return new PolicyOutcome(null, totalPrice);
    }
}