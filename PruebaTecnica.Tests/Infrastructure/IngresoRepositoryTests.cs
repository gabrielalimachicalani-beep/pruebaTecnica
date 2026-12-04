using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Domain.Entities;
using PruebaTecnica.Domain.Enums;
using PruebaTecnica.Infrastructure.Persistence;
using PruebaTecnica.Infrastructure.Repositories;
using Xunit;

namespace PruebaTecnica.Tests;

public sealed class IngresoRepositoryTests : IDisposable
{
    private readonly SqliteConnection _conexion;
    private readonly AppDbContext _db;
    private readonly IngresoRepository _repositorio;

    public IngresoRepositoryTests()
    {
        _conexion = new SqliteConnection("DataSource=:memory:");
        _conexion.Open();

        var opciones = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conexion).Options;
        _db = new AppDbContext(opciones);
        _db.Database.EnsureCreated();

        _repositorio = new IngresoRepository(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _conexion.Dispose();
    }

    private async Task<Ingreso> Guardar(
        string usuario, DateOnly fecha, decimal monto = 100m, Moneda moneda = Moneda.Bolivianos)
    {
        var ingreso = new Ingreso(usuario, monto, "Descripcion", fecha, "Sueldo", moneda);
        await _repositorio.AgregarAsync(ingreso);
        return ingreso;
    }

    [Fact]
    public async Task Agregar_PersisteTodosLosCampos()
    {
        var fecha = new DateOnly(2026, 12, 1);
        var guardado = await Guardar("ana", fecha, 80.25m, Moneda.Dolares);

        var leido = Assert.Single(await _repositorio.ObtenerPorRangoAsync("ana", null, null));

        Assert.Equal(guardado.Id, leido.Id);
        Assert.Equal("ana", leido.UsuarioId);
        Assert.Equal(80.25m, leido.Monto);
        Assert.Equal(fecha, leido.Fecha);
        Assert.Equal(Moneda.Dolares, leido.Moneda);
    }

    [Fact]
    public async Task ObtenerPorRango_DevuelveSoloLosIngresosDelUsuario()
    {
        await Guardar("ana", new DateOnly(2026, 11, 5));
        await Guardar("ana", new DateOnly(2026, 11, 20));
        await Guardar("luis", new DateOnly(2026, 11, 10));

        var resultado = await _repositorio.ObtenerPorRangoAsync("ana", null, null);

        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, i => Assert.Equal("ana", i.UsuarioId));
    }

    [Fact]
    public async Task ObtenerPorRango_IncluyeLosExtremosDelRango()
    {
        await Guardar("ana", new DateOnly(2026, 11, 5));
        await Guardar("ana", new DateOnly(2026, 11, 20));
        await Guardar("ana", new DateOnly(2026, 12, 1));

        var resultado = await _repositorio.ObtenerPorRangoAsync(
            "ana", new DateOnly(2026, 11, 5), new DateOnly(2026, 11, 20));

        Assert.Equal(2, resultado.Count);
    }

    [Fact]
    public async Task ObtenerPorRango_SoloConDesde_FiltraDesdeEsaFecha()
    {
        await Guardar("ana", new DateOnly(2026, 10, 15));
        await Guardar("ana", new DateOnly(2026, 12, 1));

        var resultado = await _repositorio.ObtenerPorRangoAsync("ana", new DateOnly(2026, 12, 1), null);

        Assert.Single(resultado);
    }

    [Fact]
    public async Task ObtenerPorRango_SoloConHasta_FiltraHastaEsaFecha()
    {
        await Guardar("ana", new DateOnly(2026, 10, 15));
        await Guardar("ana", new DateOnly(2026, 12, 1));

        var resultado = await _repositorio.ObtenerPorRangoAsync("ana", null, new DateOnly(2026, 10, 31));

        Assert.Single(resultado);
    }

    [Fact]
    public async Task ObtenerPorRango_OrdenaDelMasRecienteAlMasAntiguo()
    {
        var octubre = new DateOnly(2026, 10, 15);
        var noviembre = new DateOnly(2026, 11, 20);
        var diciembre = new DateOnly(2026, 12, 1);
        await Guardar("ana", noviembre);
        await Guardar("ana", diciembre);
        await Guardar("ana", octubre);

        var resultado = await _repositorio.ObtenerPorRangoAsync("ana", null, null);

        Assert.Equal(new[] { diciembre, noviembre, octubre }, resultado.Select(i => i.Fecha));
    }

    [Fact]
    public async Task ObtenerPorId_ConElUsuarioCorrecto_DevuelveElIngreso()
    {
        var guardado = await Guardar("pedro", new DateOnly(2026, 11, 5), 500m);

        var leido = await _repositorio.ObtenerPorIdAsync(guardado.Id, "pedro");

        Assert.NotNull(leido);
        Assert.Equal(500m, leido!.Monto);
    }

    [Fact]
    public async Task ObtenerPorId_ConOtroUsuario_DevuelveNull()
    {
        var guardado = await Guardar("pedro", new DateOnly(2026, 11, 5));

        var leido = await _repositorio.ObtenerPorIdAsync(guardado.Id, "luis");

        Assert.Null(leido);
    }

    [Fact]
    public async Task ObtenerPorId_ConIdentificadorInexistente_DevuelveNull()
    {
        await Guardar("pedro", new DateOnly(2026, 11, 5));

        var leido = await _repositorio.ObtenerPorIdAsync(Guid.NewGuid(), "pedro");

        Assert.Null(leido);
    }
}