using System;
using System.Collections.Generic;

namespace HotelApp.Domain.Models;

public partial class RoomType
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal BaseRate { get; set; }

    public int Capacity { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
