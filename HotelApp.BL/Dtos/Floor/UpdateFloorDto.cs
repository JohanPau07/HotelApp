using HotelApp.Domain.Models.Base;

namespace HotelApp.BL.Dtos.Floor;

public class UpdateFloorDto : FloorBase
{
    public Guid Id { get; set; }
}