using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Models.Objects.Block;

public sealed class BlockUpdate : BlockBase
{
    public Guid Id { get; set; }
}