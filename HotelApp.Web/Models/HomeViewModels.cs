using HotelApp.Domain.Models;

namespace HotelApp.Web.Models;

public class HomeIndexViewModel
{
    public List<Hotel> Hotels { get; set; } = new();
    public Dictionary<Guid, int> RoomCounts { get; set; } = new();
    public string? Error { get; set; }
}

public class PublicRoomViewModel
{
    public Guid Id { get; set; }
    public string Number { get; set; } = "";
    public int Floor { get; set; }
    public string TypeName { get; set; } = "-";
    public int Capacity { get; set; }
    public decimal Rate { get; set; }
    public string? Description { get; set; }
}

public class HotelRoomsViewModel
{
    public Hotel Hotel { get; set; } = null!;
    public List<PublicRoomViewModel> Rooms { get; set; } = new();
}