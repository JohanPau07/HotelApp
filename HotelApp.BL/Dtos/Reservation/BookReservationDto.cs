namespace HotelApp.BL.Dtos.Reservation;

public class BookReservationDto
{
    public Guid RoomId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int GuestCount { get; set; }

    // Huésped titular
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string DocumentId { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
}