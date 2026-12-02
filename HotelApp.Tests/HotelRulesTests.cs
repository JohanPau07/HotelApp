using HotelApp.Domain.Hotels;
using HotelApp.Domain.Models.Objects.Hotel;

namespace HotelApp.Tests;

public class HotelRulesTests
{
    private static HotelAdd ValidHotel()
    {
        return new HotelAdd
        {
            Name = "Hotel Central",
            Address = "Calle 1",
            Stars = 3
        };
    }

    [Fact]
    public void Un_hotel_valido_no_tiene_errores()
    {
        Assert.Null(HotelRules.Validate(ValidHotel()));
    }

    [Fact]
    public void El_nombre_es_obligatorio()
    {
        var hotel = ValidHotel();
        hotel.Name = "  ";

        Assert.Contains("nombre", HotelRules.Validate(hotel));
    }

    [Fact]
    public void La_direccion_es_obligatoria()
    {
        var hotel = ValidHotel();
        hotel.Address = "";

        Assert.Contains("dirección", HotelRules.Validate(hotel));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Las_estrellas_deben_estar_entre_1_y_5(byte stars)
    {
        var hotel = ValidHotel();
        hotel.Stars = stars;

        Assert.Contains("estrellas", HotelRules.Validate(hotel));
    }

    [Fact]
    public void La_descripcion_no_puede_superar_1000_caracteres()
    {
        var hotel = ValidHotel();
        hotel.Description = new string('a', 1001);

        Assert.Contains("1000", HotelRules.Validate(hotel));
    }

    [Fact]
    public void Los_servicios_no_pueden_superar_500_caracteres()
    {
        var hotel = ValidHotel();
        hotel.Services = new string('a', 501);

        Assert.Contains("500", HotelRules.Validate(hotel));
    }
}