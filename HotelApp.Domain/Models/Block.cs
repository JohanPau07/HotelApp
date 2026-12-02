namespace HotelApp.Domain.Models;

public partial class Block
{
    public Guid Id { get; set; }

    public Guid HotelId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual Hotel Hotel { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Floor> Floors { get; set; } = new List<Floor>();
}