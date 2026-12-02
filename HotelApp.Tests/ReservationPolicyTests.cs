using HotelApp.Domain.Reservations;

namespace HotelApp.Tests;

public class ReservationPolicyTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private static readonly Guid RoomId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid GuestId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid OtherStayId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    // Habitación 101: capacidad 1, tarifa 1,500 por noche
    private static readonly RoomInfo Room101 = new(RoomId, "101", 1, 1500m);

    private static DateOnly Dec(int day) => new(2026, 12, day);

    private static ReservationPolicy CreatePolicy(InMemoryReservationStore? store = null)
        => new(new InMemoryRoomCatalog().Add(Room101),
               store ?? new InMemoryReservationStore(),
               new FixedClock(Today));

    private static ReservationRequest Request(DateOnly checkIn, DateOnly checkOut, int guests = 1,
        byte status = ReservationStatus.Confirmed)
        => new(RoomId, GuestId, checkIn, checkOut, guests, status);

    // ---------- Crear reserva ----------

    [Fact]
    public async Task Reserva_valida_se_acepta_y_calcula_el_precio_por_noches()
    {
        var outcome = await CreatePolicy().EvaluateNewAsync(Request(Dec(10), Dec(13)));

        Assert.True(outcome.IsValid);
        Assert.Equal(4500m, outcome.TotalPrice); // 3 noches x 1,500
    }

    [Fact]
    public async Task Rechaza_mas_personas_que_la_capacidad_de_la_habitacion()
    {
        var outcome = await CreatePolicy().EvaluateNewAsync(Request(Dec(10), Dec(13), guests: 2));

        Assert.False(outcome.IsValid);
        Assert.Contains("permite máximo 1 personas y se indicaron 2", outcome.Error!);
    }

    [Fact]
    public async Task Rechaza_una_fecha_de_entrada_pasada()
    {
        var outcome = await CreatePolicy().EvaluateNewAsync(Request(Dec(1).AddDays(-1), Dec(3)));

        Assert.False(outcome.IsValid);
        Assert.Contains("fechas pasadas", outcome.Error!);
    }

    [Fact]
    public async Task Acepta_una_reserva_que_empieza_hoy()
    {
        var outcome = await CreatePolicy().EvaluateNewAsync(Request(Today, Today.AddDays(1)));

        Assert.True(outcome.IsValid);
    }

    [Fact]
    public async Task Rechaza_fechas_que_se_cruzan_con_otra_reserva()
    {
        var store = new InMemoryReservationStore()
            .Add(RoomId, new StayRecord(OtherStayId, Dec(10), Dec(13), ReservationStatus.Confirmed));

        var outcome = await CreatePolicy(store).EvaluateNewAsync(Request(Dec(11), Dec(14)));

        Assert.False(outcome.IsValid);
        Assert.Contains("ya está reservada en esas fechas", outcome.Error!);
    }

    [Fact]
    public async Task Permite_entrar_el_mismo_dia_que_otro_huesped_sale()
    {
        var store = new InMemoryReservationStore()
            .Add(RoomId, new StayRecord(OtherStayId, Dec(10), Dec(13), ReservationStatus.Confirmed));

        var outcome = await CreatePolicy(store).EvaluateNewAsync(Request(Dec(13), Dec(15)));

        Assert.True(outcome.IsValid);
    }

    [Fact]
    public async Task Una_reserva_cancelada_no_bloquea_las_fechas()
    {
        var store = new InMemoryReservationStore()
            .Add(RoomId, new StayRecord(OtherStayId, Dec(10), Dec(13), ReservationStatus.Cancelled));

        var outcome = await CreatePolicy(store).EvaluateNewAsync(Request(Dec(10), Dec(13)));

        Assert.True(outcome.IsValid);
    }

    [Fact]
    public async Task Rechaza_una_habitacion_que_no_existe()
    {
        var request = new ReservationRequest(Guid.NewGuid(), GuestId, Dec(10), Dec(13), 1, ReservationStatus.Confirmed);

        var outcome = await CreatePolicy().EvaluateNewAsync(request);

        Assert.False(outcome.IsValid);
        Assert.Contains("no existe", outcome.Error!);
    }

    [Fact]
    public async Task Rechaza_una_salida_anterior_a_la_entrada()
    {
        var outcome = await CreatePolicy().EvaluateNewAsync(Request(Dec(13), Dec(10)));

        Assert.False(outcome.IsValid);
        Assert.Contains("posterior a la de entrada", outcome.Error!);
    }

    [Fact]
    public async Task Sin_titular_se_rechaza_pero_con_checkGuest_false_se_puede_validar_la_estadia_antes()
    {
        var noGuest = new ReservationRequest(RoomId, Guid.Empty, Dec(10), Dec(13), 1, ReservationStatus.Confirmed);

        var strict = await CreatePolicy().EvaluateNewAsync(noGuest);
        var stayOnly = await CreatePolicy().EvaluateNewAsync(noGuest, checkGuest: false);

        Assert.False(strict.IsValid);
        Assert.Contains("titular es obligatorio", strict.Error!);
        Assert.True(stayOnly.IsValid);
    }

    // ---------- Modificar o cancelar ----------

    [Fact]
    public async Task RN020_no_se_puede_modificar_una_reserva_cancelada()
    {
        var current = new CurrentReservation(ReservationStatus.Cancelled, 4500m);

        var outcome = await CreatePolicy().EvaluateUpdateAsync(OtherStayId, Request(Dec(10), Dec(14)), current);

        Assert.False(outcome.IsValid);
        Assert.Contains("completada o cancelada no puede modificarse", outcome.Error!);
    }

    [Fact]
    public async Task RN020_no_se_puede_modificar_una_reserva_completada()
    {
        var current = new CurrentReservation(ReservationStatus.Completed, 4500m);

        var outcome = await CreatePolicy().EvaluateUpdateAsync(OtherStayId, Request(Dec(10), Dec(14)), current);

        Assert.False(outcome.IsValid);
    }

    [Fact]
    public async Task Al_modificar_una_reserva_no_choca_consigo_misma()
    {
        var store = new InMemoryReservationStore()
            .Add(RoomId, new StayRecord(OtherStayId, Dec(10), Dec(13), ReservationStatus.Confirmed));
        var current = new CurrentReservation(ReservationStatus.Confirmed, 4500m);

        var outcome = await CreatePolicy(store).EvaluateUpdateAsync(OtherStayId, Request(Dec(10), Dec(14)), current);

        Assert.True(outcome.IsValid);
        Assert.Equal(6000m, outcome.TotalPrice); // 4 noches x 1,500: el precio se recalcula
    }

    [Fact]
    public async Task Al_cancelar_se_conserva_el_precio_y_no_se_revisa_la_disponibilidad()
    {
        // Otra reserva ocupa las mismas fechas: modificar chocaría, pero cancelar siempre se permite
        var otherId = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var store = new InMemoryReservationStore()
            .Add(RoomId, new StayRecord(otherId, Dec(10), Dec(13), ReservationStatus.Confirmed));
        var current = new CurrentReservation(ReservationStatus.Confirmed, 4500m);

        var cancel = Request(Dec(10), Dec(13), status: ReservationStatus.Cancelled);
        var outcome = await CreatePolicy(store).EvaluateUpdateAsync(OtherStayId, cancel, current);

        Assert.True(outcome.IsValid);
        Assert.Equal(4500m, outcome.TotalPrice);
    }

    // ---------- Fallos de la base de datos ----------

    [Fact]
    public async Task Si_falla_la_consulta_de_habitaciones_devuelve_un_error_y_no_lanza_excepcion()
    {
        var policy = new ReservationPolicy(new FailingRoomCatalog(), new InMemoryReservationStore(), new FixedClock(Today));

        var outcome = await policy.EvaluateNewAsync(Request(Dec(10), Dec(13)));

        Assert.False(outcome.IsValid);
        Assert.Contains("No se pudo", outcome.Error);
    }

    [Fact]
    public async Task Si_falla_la_consulta_de_reservas_devuelve_un_error_y_no_lanza_excepcion()
    {
        var policy = new ReservationPolicy(new InMemoryRoomCatalog().Add(Room101), new FailingReservationStore(), new FixedClock(Today));

        var outcome = await policy.EvaluateNewAsync(Request(Dec(10), Dec(13)));

        Assert.False(outcome.IsValid);
        Assert.Contains("No se pudo", outcome.Error);
    }
}