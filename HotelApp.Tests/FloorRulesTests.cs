using HotelApp.Domain.Floors;
using HotelApp.Domain.Models.Objects.Floor;

namespace HotelApp.Tests;

public class FloorRulesTests
{
    private static FloorAdd ValidFloor()
    {
        return new FloorAdd
        {
            HotelId = Guid.NewGuid(),
            Number = 1
        };
    }

    [Fact]
    public void Un_piso_valido_no_tiene_errores()
    {
        Assert.Null(FloorRules.Validate(ValidFloor()));
    }

    [Fact]
    public void El_hotel_es_obligatorio()
    {
        var floor = ValidFloor();
        floor.HotelId = Guid.Empty;

        Assert.Contains("hotel", FloorRules.Validate(floor));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void El_numero_de_piso_debe_ser_mayor_que_cero(int number)
    {
        var floor = ValidFloor();
        floor.Number = number;

        Assert.Contains("número", FloorRules.Validate(floor));
    }

    [Fact]
    public void El_bloque_debe_pertenecer_al_mismo_hotel()
    {
        var error = FloorRules.ValidateBlockBelongsToHotel(Guid.NewGuid(), Guid.NewGuid());

        Assert.Contains("no pertenece", error);
    }

    [Fact]
    public void Un_bloque_del_mismo_hotel_es_valido()
    {
        var hotelId = Guid.NewGuid();

        Assert.Null(FloorRules.ValidateBlockBelongsToHotel(hotelId, hotelId));
    }

    [Fact]
    public void El_mensaje_de_duplicado_distingue_si_hay_bloque()
    {
        Assert.Contains("en ese bloque", FloorRules.DuplicateMessage(2, true));
        Assert.Contains("sin bloque", FloorRules.DuplicateMessage(2, false));
    }
}