using Moq;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Exceptions;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Application.Services;
using PruebaTecnica.Domain.Entities;
using PruebaTecnica.Domain.Enums;
using PruebaTecnica.Domain.Exceptions;
using Xunit;

namespace PruebaTecnica.Tests;

public class BalanceServiceTests
{
    private static readonly DateOnly Fecha = new(2026, 12, 1);
    private static readonly DateOnly Inicio = new(2026, 12, 1);
    private static readonly DateOnly Fin = new(2026, 12, 31);

    private static Ingreso Bob(string usuario, decimal monto) =>
        new(usuario, monto, "Ingreso", Fecha, "Sueldo", Moneda.Bolivianos);

    private static Ingreso Usd(string usuario, decimal monto) =>
        new(usuario, monto, "Ingreso", Fecha, "Freelance", Moneda.Dolares);

    private static ObtenerBalanceRequest Solicitud(
        string usuario = "carla",
        DateOnly? desde = null,
        DateOnly? hasta = null,
        Moneda moneda = Moneda.Bolivianos) =>
        new()
        {
            UsuarioId = usuario,
            Desde = desde ?? Inicio,
            Hasta = hasta ?? Fin,
            Moneda = moneda
        };

    private static (BalanceService Servicio, Mock<IIngresoRepository> Repositorio, Mock<ITipoCambioService> TipoCambio)
        Crear(string usuario, IReadOnlyList<Ingreso> ingresos, decimal tasa = 6.92m)
    {
        var repositorio = new Mock<IIngresoRepository>();
        repositorio
            .Setup(r => r.ObtenerPorRangoAsync(usuario, It.IsAny<DateOnly?>(), It.IsAny<DateOnly?>()))
            .ReturnsAsync(ingresos);

        var tipoCambio = new Mock<ITipoCambioService>();
        tipoCambio
            .Setup(t => t.ObtenerUsdBobAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TipoCambioResponse("USD", "BOB", tasa, DateTimeOffset.UtcNow, "Prueba"));

        return (new BalanceService(repositorio.Object, tipoCambio.Object), repositorio, tipoCambio);
    }

    private static void NuncaConsultaElTipoDeCambio(Mock<ITipoCambioService> tipoCambio) =>
        tipoCambio.Verify(t => t.ObtenerUsdBobAsync(It.IsAny<CancellationToken>()), Times.Never);

    // ---------- Ejemplos del enunciado ----------

    [Fact]
    public async Task Ejemplo1_BalanceEnBolivianos_Es5692()
    {
        var ingresos = new List<Ingreso> { Bob("carla", 3000m), Usd("carla", 100m), Bob("carla", 2000m) };
        var (servicio, _, _) = Crear("carla", ingresos);

        var resultado = await servicio.ObtenerBalanceAsync(Solicitud(moneda: Moneda.Bolivianos));

        Assert.Equal(3, resultado.CantidadIngresos);
        Assert.Equal(5000m, resultado.SumaDirecta);
        Assert.Equal(692m, resultado.SumaConvertida);
        Assert.Equal(6.92m, resultado.TipoCambioUsdBob);
        Assert.Equal(5692m, resultado.BalanceTotal);
    }

    [Fact]
    public async Task Ejemplo2_BalanceEnDolares_Es1350()
    {
        var ingresos = new List<Ingreso> { Bob("roberto", 6920m), Usd("roberto", 200m), Usd("roberto", 150m) };
        var (servicio, _, _) = Crear("roberto", ingresos);

        var resultado = await servicio.ObtenerBalanceAsync(
            Solicitud("roberto", new DateOnly(2026, 9, 3), new DateOnly(2026, 12, 3), Moneda.Dolares));

        Assert.Equal(350m, resultado.SumaDirecta);
        Assert.Equal(1000m, resultado.SumaConvertida);
        Assert.Equal(1350m, resultado.BalanceTotal);
    }

    // ---------- Conversión y redondeo ----------

    [Fact]
    public async Task EnBolivianos_SinIngresosEnDolares_NoConsultaElTipoDeCambio()
    {
        var (servicio, _, tipoCambio) = Crear("carla", new List<Ingreso> { Bob("carla", 3000m) });

        var resultado = await servicio.ObtenerBalanceAsync(Solicitud(moneda: Moneda.Bolivianos));

        Assert.Equal(3000m, resultado.BalanceTotal);
        Assert.Equal(0m, resultado.SumaConvertida);
        Assert.Null(resultado.TipoCambioUsdBob);
        NuncaConsultaElTipoDeCambio(tipoCambio);
    }

    [Fact]
    public async Task EnDolares_SinIngresosEnBolivianos_NoConsultaElTipoDeCambio()
    {
        var (servicio, _, tipoCambio) = Crear("carla", new List<Ingreso> { Usd("carla", 250m) });

        var resultado = await servicio.ObtenerBalanceAsync(Solicitud(moneda: Moneda.Dolares));

        Assert.Equal(250m, resultado.BalanceTotal);
        Assert.Null(resultado.TipoCambioUsdBob);
        NuncaConsultaElTipoDeCambio(tipoCambio);
    }

    [Fact]
    public async Task SinIngresosEnElPeriodo_DevuelveCeroSinConsultarElTipoDeCambio()
    {
        var (servicio, _, tipoCambio) = Crear("carla", new List<Ingreso>());

        var resultado = await servicio.ObtenerBalanceAsync(Solicitud());

        Assert.Equal(0, resultado.CantidadIngresos);
        Assert.Equal(0m, resultado.BalanceTotal);
        NuncaConsultaElTipoDeCambio(tipoCambio);
    }

    [Fact]
    public async Task EnDolares_RedondeaLaConversionADosDecimales()
    {
        // 100 BOB / 6.92 = 14.4508... -> 14.45
        var (servicio, _, _) = Crear("carla", new List<Ingreso> { Bob("carla", 100m) });

        var resultado = await servicio.ObtenerBalanceAsync(Solicitud(moneda: Moneda.Dolares));

        Assert.Equal(14.45m, resultado.SumaConvertida);
        Assert.Equal(14.45m, resultado.BalanceTotal);
    }

    // ---------- Fallos del tipo de cambio ----------

    [Fact]
    public async Task SiElTipoDeCambioNoEstaDisponible_PropagaLaExcepcion()
    {
        var (servicio, _, tipoCambio) = Crear("carla", new List<Ingreso> { Usd("carla", 100m) });
        tipoCambio
            .Setup(t => t.ObtenerUsdBobAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TipoCambioNoDisponibleException("fallo"));

        await Assert.ThrowsAsync<TipoCambioNoDisponibleException>(() =>
            servicio.ObtenerBalanceAsync(Solicitud()));
    }

    [Fact]
    public async Task ConTasaNoValida_LanzaTipoCambioNoDisponibleException()
    {
        var (servicio, _, _) = Crear("carla", new List<Ingreso> { Usd("carla", 100m) }, tasa: 0m);

        await Assert.ThrowsAsync<TipoCambioNoDisponibleException>(() =>
            servicio.ObtenerBalanceAsync(Solicitud()));
    }

    // ---------- Filtros y validaciones ----------

    [Fact]
    public async Task ConsultaAlRepositorioConElUsuarioNormalizadoYElRango()
    {
        var (servicio, repositorio, _) = Crear("carla", new List<Ingreso>());

        await servicio.ObtenerBalanceAsync(Solicitud("  CARLA ", Inicio, Fin));

        repositorio.Verify(r => r.ObtenerPorRangoAsync("carla", Inicio, Fin), Times.Once);
    }

    private static async Task AssertErrorAsync(ObtenerBalanceRequest solicitud, string mensajeEsperado)
    {
        var (servicio, _, _) = Crear("carla", new List<Ingreso>());

        var ex = await Assert.ThrowsAsync<DomainException>(() => servicio.ObtenerBalanceAsync(solicitud));

        Assert.Equal(mensajeEsperado, ex.Message);
    }

    [Fact]
    public Task SinUsuario_LanzaDomainException() =>
        AssertErrorAsync(Solicitud(usuario: "  "), "El usuario es obligatorio.");

    [Fact]
    public Task SinFechaDeInicio_LanzaDomainException() =>
        AssertErrorAsync(Solicitud(desde: default(DateOnly)), "La fecha de inicio del período es obligatoria.");

    [Fact]
    public Task SinFechaDeFin_LanzaDomainException() =>
        AssertErrorAsync(Solicitud(hasta: default(DateOnly)), "La fecha de fin del período es obligatoria.");

    [Fact]
    public Task ConInicioPosteriorAFin_LanzaDomainException() =>
        AssertErrorAsync(
            Solicitud(desde: new DateOnly(2026, 12, 31), hasta: new DateOnly(2026, 12, 1)),
            "La fecha de inicio no puede ser posterior a la fecha de fin.");

    [Fact]
    public Task ConMonedaNoSoportada_LanzaDomainException() =>
        AssertErrorAsync(
            Solicitud(moneda: (Moneda)99),
            "La moneda solo puede ser Bolivianos o Dolares.");
}