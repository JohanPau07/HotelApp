using HotelApp.Domain.Reservations;

namespace HotelApp.Tests;

public class ReservationRulesTests
{
    private static DateOnly Dec(int day) => new(2026, 12, day);

    [Fact]
    public void Dos_estadias_que_se_montan_se_cruzan()
        => Assert.True(ReservationRules.Overlaps(Dec(10), Dec(13), Dec(12), Dec(15)));

    [Fact]
    public void Una_estadia_contenida_en_otra_se_cruza()
        => Assert.True(ReservationRules.Overlaps(Dec(10), Dec(20), Dec(12), Dec(14)));

    [Fact]
    public void El_dia_de_salida_puede_ser_el_dia_de_entrada_de_la_siguiente()
        => Assert.False(ReservationRules.Overlaps(Dec(10), Dec(13), Dec(13), Dec(15)));

    [Fact]
    public void Estadias_separadas_no_se_cruzan()
        => Assert.False(ReservationRules.Overlaps(Dec(1), Dec(3), Dec(10), Dec(12)));

    [Fact]
    public void El_precio_es_noches_por_tarifa()
    {
        var room = new RoomInfo(Guid.NewGuid(), "212", 2, 4000m);

        Assert.Equal(8000m, ReservationRules.CalculateTotal(room, Dec(10), Dec(12)));
    }

    [Fact]
    public void Solo_los_estados_completada_y_cancelada_son_finales()
    {
        Assert.True(ReservationStatus.IsFinal(ReservationStatus.Completed));
        Assert.True(ReservationStatus.IsFinal(ReservationStatus.Cancelled));
        Assert.False(ReservationStatus.IsFinal(ReservationStatus.Pending));
        Assert.False(ReservationStatus.IsFinal(ReservationStatus.Confirmed));
        Assert.False(ReservationStatus.IsFinal(ReservationStatus.InProgress));
    }

    [Fact]
    public void Un_estado_mayor_que_cancelada_no_es_valido()
    {
        var request = new ReservationRequest(Guid.NewGuid(), Guid.NewGuid(), Dec(10), Dec(12), 1, 9);

        Assert.Contains("estado de la reserva no es válido", ReservationRules.ValidateStay(request)!);
    }

    [Fact]
    public void Una_reserva_con_datos_correctos_no_tiene_errores()
    {
        var request = new ReservationRequest(Guid.NewGuid(), Guid.NewGuid(), Dec(10), Dec(12), 2, ReservationStatus.Confirmed);

        Assert.Null(ReservationRules.ValidateRequest(request));
    }
}