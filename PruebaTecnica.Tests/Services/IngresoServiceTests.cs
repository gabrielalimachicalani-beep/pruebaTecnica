using Moq;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Application.Services;
using PruebaTecnica.Domain.Entities;
using PruebaTecnica.Domain.Enums;
using PruebaTecnica.Domain.Exceptions;
using Xunit;

namespace PruebaTecnica.Tests;

public class IngresoServiceTests
{
    private static readonly DateOnly Fecha = new(2026, 12, 1);

    private readonly Mock<IIngresoRepository> _repositorio = new();
    private readonly IngresoService _servicio;

    public IngresoServiceTests() => _servicio = new IngresoService(_repositorio.Object);

    private static Ingreso NuevoIngreso(string usuario = "ana", decimal monto = 100m) =>
        new(usuario, monto, "Descripcion", Fecha, "Sueldo", Moneda.Bolivianos);

    private static IReadOnlyList<Ingreso> Lista(params Ingreso[] ingresos) => ingresos;

    private static RegistrarIngresoRequest SolicitudValida() => new()
    {
        UsuarioId = "Ana",
        Monto = 1500.50m,
        Descripcion = "Sueldo",
        Fecha = Fecha,
        Origen = "Sueldo",
        Moneda = Moneda.Bolivianos
    };

    // ---------- Registrar ----------

    [Fact]
    public async Task Registrar_ConDatosValidos_GuardaUnaVezYDevuelveElIngresoConId()
    {
        var respuesta = await _servicio.RegistrarAsync(SolicitudValida());

        Assert.NotEqual(Guid.Empty, respuesta.Id);
        Assert.Equal("ana", respuesta.UsuarioId);
        Assert.Equal(1500.50m, respuesta.Monto);
        _repositorio.Verify(
            r => r.AgregarAsync(It.Is<Ingreso>(i => i.Id == respuesta.Id && i.UsuarioId == "ana")),
            Times.Once);
    }

    [Fact]
    public async Task Registrar_ConMonedaNoSoportada_LanzaDomainExceptionYNoGuarda()
    {
        var solicitud = SolicitudValida() with { Moneda = (Moneda)99 };

        await Assert.ThrowsAsync<DomainException>(() => _servicio.RegistrarAsync(solicitud));

        _repositorio.Verify(r => r.AgregarAsync(It.IsAny<Ingreso>()), Times.Never);
    }

    [Fact]
    public async Task Registrar_DosIngresosConLosMismosDatos_TienenIdentificadoresDistintos()
    {
        var primero = await _servicio.RegistrarAsync(SolicitudValida());
        var segundo = await _servicio.RegistrarAsync(SolicitudValida());

        Assert.NotEqual(primero.Id, segundo.Id);
    }

    // ---------- Historial ----------

    [Fact]
    public async Task ObtenerHistorial_ConIngresos_DevuelveTotalYUsuarioNormalizado()
    {
        _repositorio
            .Setup(r => r.ObtenerPorRangoAsync("ana", null, null))
            .ReturnsAsync(Lista(NuevoIngreso(), NuevoIngreso(monto: 200m)));

        var historial = await _servicio.ObtenerHistorialAsync("  ANA ");

        Assert.Equal("ana", historial.UsuarioId);
        Assert.Equal(2, historial.Total);
        Assert.Equal(2, historial.Ingresos.Count);
    }

    [Fact]
    public async Task ObtenerHistorial_SinIngresos_DevuelveTotalCeroYListaVacia()
    {
        _repositorio
            .Setup(r => r.ObtenerPorRangoAsync("maria", null, null))
            .ReturnsAsync(Lista());

        var historial = await _servicio.ObtenerHistorialAsync("maria");

        Assert.Equal(0, historial.Total);
        Assert.Empty(historial.Ingresos);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ObtenerHistorial_ConUsuarioVacio_LanzaDomainExceptionYNoConsultaElRepositorio(string usuario)
    {
        var ex = await Assert.ThrowsAsync<DomainException>(() => _servicio.ObtenerHistorialAsync(usuario));

        Assert.Equal("El usuario es obligatorio.", ex.Message);
        _repositorio.Verify(
            r => r.ObtenerPorRangoAsync(It.IsAny<string>(), It.IsAny<DateOnly?>(), It.IsAny<DateOnly?>()),
            Times.Never);
    }

    // ---------- Búsqueda por rango ----------

    [Fact]
    public async Task Buscar_ConDesdePosteriorAHasta_LanzaDomainException()
    {
        var solicitud = new BuscarIngresosRequest
        {
            UsuarioId = "ana",
            Desde = new DateOnly(2026, 12, 10),
            Hasta = new DateOnly(2026, 12, 1)
        };

        var ex = await Assert.ThrowsAsync<DomainException>(() => _servicio.BuscarAsync(solicitud));

        Assert.Equal("La fecha 'desde' no puede ser posterior a la fecha 'hasta'.", ex.Message);
    }

    [Fact]
    public async Task Buscar_PasaElUsuarioYElRangoAlRepositorio()
    {
        var desde = new DateOnly(2026, 11, 1);
        var hasta = new DateOnly(2026, 11, 30);
        _repositorio
            .Setup(r => r.ObtenerPorRangoAsync("ana", desde, hasta))
            .ReturnsAsync(Lista(NuevoIngreso()));

        var historial = await _servicio.BuscarAsync(
            new BuscarIngresosRequest { UsuarioId = "ANA", Desde = desde, Hasta = hasta });

        Assert.Equal(1, historial.Total);
        _repositorio.Verify(r => r.ObtenerPorRangoAsync("ana", desde, hasta), Times.Once);
    }

    // ---------- Consulta de un ingreso ----------

    [Fact]
    public async Task Consultar_ConIngresoExistente_DevuelveSusDetalles()
    {
        var ingreso = NuevoIngreso("pedro", 500m);
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(ingreso.Id, "pedro"))
            .ReturnsAsync(ingreso);

        var respuesta = await _servicio.ConsultarAsync(
            new ConsultarIngresoRequest { Id = ingreso.Id, UsuarioId = "pedro" });

        Assert.NotNull(respuesta);
        Assert.Equal(ingreso.Id, respuesta!.Id);
        Assert.Equal(500m, respuesta.Monto);
        Assert.Equal("pedro", respuesta.UsuarioId);
    }

    [Fact]
    public async Task Consultar_ConIngresoInexistente_DevuelveNull()
    {
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(It.IsAny<Guid>(), It.IsAny<string>()))
            .ReturnsAsync((Ingreso?)null);

        var respuesta = await _servicio.ConsultarAsync(
            new ConsultarIngresoRequest { Id = Guid.NewGuid(), UsuarioId = "luis" });

        Assert.Null(respuesta);
    }

    [Fact]
    public async Task Consultar_NormalizaElUsuarioAntesDeBuscar()
    {
        var ingreso = NuevoIngreso("pedro");
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(ingreso.Id, "pedro"))
            .ReturnsAsync(ingreso);

        var respuesta = await _servicio.ConsultarAsync(
            new ConsultarIngresoRequest { Id = ingreso.Id, UsuarioId = "  PEDRO " });

        Assert.NotNull(respuesta);
    }

    [Fact]
    public async Task Consultar_ConIdentificadorVacio_LanzaDomainException()
    {
        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            _servicio.ConsultarAsync(new ConsultarIngresoRequest { Id = Guid.Empty, UsuarioId = "pedro" }));

        Assert.Equal("El identificador del ingreso es obligatorio.", ex.Message);
    }
}