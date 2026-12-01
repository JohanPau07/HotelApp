using HotelApp.Domain.Reservations;

namespace HotelApp.Tests;

// El núcleo del negocio no puede depender de la persistencia
public class ArchitectureTests
{
    [Fact]
    public void El_dominio_no_referencia_Entity_Framework_ni_SQL_Server()
    {
        var referenced = typeof(ReservationPolicy).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? "")
            .ToList();

        Assert.False(referenced.Any(n => n.StartsWith("Microsoft.EntityFrameworkCore")));
        Assert.False(referenced.Any(n => n.StartsWith("Microsoft.Data.SqlClient")));
        Assert.False(referenced.Any(n => n.StartsWith("System.Data.SqlClient")));
    }

    [Fact]
    public void El_dominio_no_referencia_las_capas_de_persistencia_ni_de_aplicacion()
    {
        var referenced = typeof(ReservationPolicy).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? "")
            .ToList();

        Assert.False(referenced.Contains("HotelApp.DAL"));
        Assert.False(referenced.Contains("HotelApp.BL"));
        Assert.False(referenced.Contains("HotelApp.Web"));
    }
}