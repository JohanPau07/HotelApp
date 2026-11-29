using HotelApp.DAL.Models;

namespace HotelApp.Web.Models;

public class HomeIndexViewModel
{
    public List<Hotel> Hotels { get; set; } = new();
    public Dictionary<Guid, int> RoomCounts { get; set; } = new();
    public string? Error { get; set; }
}