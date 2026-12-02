using HotelApp.Domain.Guests;
using HotelApp.Domain.Models.Objects.Guest;

namespace HotelApp.Tests;

public class GuestRulesTests
{
    private static GuestAdd ValidGuest()
    {
        return new GuestAdd
        {
            FirstName = "Ana",
            LastName = "Pérez",
            DocumentId = "001-0000000-1",
            Email = "ana@correo.com"
        };
    }

    [Fact]
    public void Un_huesped_valido_no_tiene_errores()
    {
        Assert.Null(GuestRules.Validate(ValidGuest()));
    }

    [Fact]
    public void El_nombre_es_obligatorio()
    {
        var guest = ValidGuest();
        guest.FirstName = " ";

        Assert.Contains("nombre", GuestRules.Validate(guest));
    }

    [Fact]
    public void El_apellido_es_obligatorio()
    {
        var guest = ValidGuest();
        guest.LastName = "";

        Assert.Contains("apellido", GuestRules.Validate(guest));
    }

    [Fact]
    public void El_documento_es_obligatorio()
    {
        var guest = ValidGuest();
        guest.DocumentId = "";

        Assert.Contains("documento", GuestRules.Validate(guest));
    }

    [Fact]
    public void Un_correo_sin_arroba_no_es_valido()
    {
        var guest = ValidGuest();
        guest.Email = "ana.correo.com";

        Assert.Contains("correo", GuestRules.Validate(guest));
    }

    [Fact]
    public void El_correo_es_opcional()
    {
        var guest = ValidGuest();
        guest.Email = null;

        Assert.Null(GuestRules.Validate(guest));
    }
}