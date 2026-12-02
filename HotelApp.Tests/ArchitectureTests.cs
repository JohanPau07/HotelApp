using HotelApp.BL.Services;
using HotelApp.Domain.Reservations;

namespace HotelApp.Tests;

// Las dependencias solo apuntan hacia adentro: Infrastructure -> BL -> Domain
public class ArchitectureTests
{
    private static List<string> ReferencedBy(Type type)
    {
        return type.Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? "")
            .ToList();
    }

    [Fact]
    public void El_dominio_no_referencia_Entity_Framework_ni_SQL_Server()
    {
        var referenced = ReferencedBy(typeof(ReservationPolicy));

        Assert.DoesNotContain(referenced, n => n.StartsWith("Microsoft.EntityFrameworkCore"));
        Assert.DoesNotContain(referenced, n => n.StartsWith("Microsoft.Data.SqlClient"));
        Assert.DoesNotContain(referenced, n => n.StartsWith("System.Data.SqlClient"));
    }

    [Fact]
    public void El_dominio_no_referencia_otras_capas()
    {
        var referenced = ReferencedBy(typeof(ReservationPolicy));

        Assert.DoesNotContain("HotelApp.Infrastructure", referenced);
        Assert.DoesNotContain("HotelApp.BL", referenced);
        Assert.DoesNotContain("HotelApp.Web", referenced);
        Assert.DoesNotContain("HotelApp.Api", referenced);
    }

    [Fact]
    public void La_aplicacion_no_referencia_Entity_Framework_ni_SQL_Server()
    {
        var referenced = ReferencedBy(typeof(ReservationService));

        Assert.DoesNotContain(referenced, n => n.StartsWith("Microsoft.EntityFrameworkCore"));
        Assert.DoesNotContain(referenced, n => n.StartsWith("Microsoft.Data.SqlClient"));
        Assert.DoesNotContain(referenced, n => n.StartsWith("System.Data.SqlClient"));
    }

    [Fact]
    public void La_aplicacion_no_referencia_la_infraestructura_ni_la_web()
    {
        var referenced = ReferencedBy(typeof(ReservationService));

        Assert.DoesNotContain("HotelApp.Infrastructure", referenced);
        Assert.DoesNotContain("HotelApp.Web", referenced);
        Assert.DoesNotContain("HotelApp.Api", referenced);
    }
}