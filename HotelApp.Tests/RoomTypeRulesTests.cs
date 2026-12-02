using HotelApp.Domain.Models.Objects.RoomType;
using HotelApp.Domain.RoomTypes;

namespace HotelApp.Tests;

public class RoomTypeRulesTests
{
    private static RoomTypeAdd ValidRoomType()
    {
        return new RoomTypeAdd
        {
            Name = "Suite",
            BaseRate = 1500m,
            Capacity = 2
        };
    }

    [Fact]
    public void Un_tipo_de_habitacion_valido_no_tiene_errores()
    {
        Assert.Null(RoomTypeRules.Validate(ValidRoomType()));
    }

    [Fact]
    public void El_nombre_es_obligatorio()
    {
        var roomType = ValidRoomType();
        roomType.Name = " ";

        Assert.Contains("nombre", RoomTypeRules.Validate(roomType));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void La_tarifa_base_debe_ser_mayor_que_cero(decimal rate)
    {
        var roomType = ValidRoomType();
        roomType.BaseRate = rate;

        Assert.Contains("tarifa", RoomTypeRules.Validate(roomType));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void La_capacidad_debe_ser_mayor_que_cero(int capacity)
    {
        var roomType = ValidRoomType();
        roomType.Capacity = capacity;

        Assert.Contains("capacidad", RoomTypeRules.Validate(roomType));
    }
}