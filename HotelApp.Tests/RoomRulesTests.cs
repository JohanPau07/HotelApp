using HotelApp.Domain.Models.Objects.Room;
using HotelApp.Domain.Rooms;

namespace HotelApp.Tests;

public class RoomRulesTests
{
    private static RoomAdd ValidRoom()
    {
        return new RoomAdd
        {
            FloorId = Guid.NewGuid(),
            RoomTypeId = Guid.NewGuid(),
            Number = "101",
            Capacity = 2,
            Rate = 1500m,
            Status = RoomStatus.Available
        };
    }

    [Fact]
    public void Una_habitacion_valida_no_tiene_errores()
    {
        Assert.Null(RoomRules.Validate(ValidRoom()));
    }

    [Fact]
    public void El_piso_es_obligatorio()
    {
        var room = ValidRoom();
        room.FloorId = Guid.Empty;

        Assert.Contains("piso", RoomRules.Validate(room));
    }

    [Fact]
    public void El_tipo_de_habitacion_es_obligatorio()
    {
        var room = ValidRoom();
        room.RoomTypeId = Guid.Empty;

        Assert.Contains("tipo", RoomRules.Validate(room));
    }

    [Fact]
    public void El_numero_es_obligatorio()
    {
        var room = ValidRoom();
        room.Number = " ";

        Assert.Contains("número", RoomRules.Validate(room));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void La_capacidad_debe_ser_mayor_que_cero(int capacity)
    {
        var room = ValidRoom();
        room.Capacity = capacity;

        Assert.Contains("capacidad", RoomRules.Validate(room));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void La_tarifa_debe_ser_mayor_que_cero(decimal rate)
    {
        var room = ValidRoom();
        room.Rate = rate;

        Assert.Contains("tarifa", RoomRules.Validate(room));
    }

    [Fact]
    public void El_estado_debe_ser_valido()
    {
        var room = ValidRoom();
        room.Status = 6;

        Assert.Contains("estado", RoomRules.Validate(room));
    }

    [Fact]
    public void La_descripcion_no_puede_superar_500_caracteres()
    {
        var room = ValidRoom();
        room.Description = new string('a', 501);

        Assert.Contains("500", RoomRules.Validate(room));
    }

    [Fact]
    public void El_mensaje_de_duplicado_incluye_el_numero()
    {
        Assert.Contains("101", RoomRules.DuplicateMessage("101"));
    }
}