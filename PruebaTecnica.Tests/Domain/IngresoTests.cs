using PruebaTecnica.Domain.Entities;
using PruebaTecnica.Domain.Enums;
using PruebaTecnica.Domain.Exceptions;
using Xunit;

namespace PruebaTecnica.Tests;

public class IngresoTests
{
    private static readonly DateOnly FechaValida = new(2026, 12, 1);

    private static Ingreso Crear(
        string usuario = "ana",
        decimal monto = 100m,
        string descripcion = "Sueldo",
        DateOnly? fecha = null,
        string origen = "Sueldo",
        Moneda moneda = Moneda.Bolivianos) =>
        new(usuario, monto, descripcion, fecha ?? FechaValida, origen, moneda);

    private static void AssertError(string mensajeEsperado, Func<Ingreso> accion)
    {
        var ex = Assert.Throws<DomainException>(accion);
        Assert.Equal(mensajeEsperado, ex.Message);
    }

    [Fact]
    public void Crear_ConDatosValidos_AsignaLosValores()
    {
        var ingreso = Crear(
            monto: 1500.50m,
            descripcion: "  Sueldo de noviembre  ",
            origen: " Sueldo ",
            moneda: Moneda.Dolares);

        Assert.Equal(1500.50m, ingreso.Monto);
        Assert.Equal("Sueldo de noviembre", ingreso.Descripcion);
        Assert.Equal("Sueldo", ingreso.Origen);
        Assert.Equal(Moneda.Dolares, ingreso.Moneda);
        Assert.Equal(FechaValida, ingreso.Fecha);
    }

    [Fact]
    public void Crear_AsignaUnIdentificadorUnicoACadaIngreso()
    {
        var primero = Crear();
        var segundo = Crear();

        Assert.NotEqual(Guid.Empty, primero.Id);
        Assert.NotEqual(primero.Id, segundo.Id);
    }

    [Theory]
    [InlineData("Ana", "ana")]
    [InlineData("  LUIS ", "luis")]
    public void Crear_NormalizaElUsuario(string entrada, string esperado)
    {
        var ingreso = Crear(usuario: entrada);

        Assert.Equal(esperado, ingreso.UsuarioId);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-5.0)]
    [InlineData(-0.01)]
    public void Crear_ConMontoNoPositivo_LanzaDomainException(double monto) =>
        AssertError("El monto debe ser mayor a cero.", () => Crear(monto: (decimal)monto));

    [Fact]
    public void Crear_ConMasDeDosDecimales_LanzaDomainException() =>
        AssertError("El monto admite como máximo 2 decimales.", () => Crear(monto: 10.123m));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Crear_ConUsuarioVacio_LanzaDomainException(string usuario) =>
        AssertError("El usuario es obligatorio.", () => Crear(usuario: usuario));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Crear_ConDescripcionVacia_LanzaDomainException(string descripcion) =>
        AssertError("La descripción es obligatoria.", () => Crear(descripcion: descripcion));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Crear_ConOrigenVacio_LanzaDomainException(string origen) =>
        AssertError("El origen es obligatorio.", () => Crear(origen: origen));

    [Fact]
    public void Crear_ConFechaFutura_LanzaDomainException()
    {
        var manana = DateOnly.FromDateTime(DateTime.Today).AddDays(1);

        AssertError("La fecha no puede ser futura.", () => Crear(fecha: manana));
    }

    [Fact]
    public void Crear_ConFechaDeHoy_EsValido()
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        var ingreso = Crear(fecha: hoy);

        Assert.Equal(hoy, ingreso.Fecha);
    }

    [Fact]
    public void Crear_SinFecha_LanzaDomainException() =>
        AssertError("La fecha es obligatoria.", () => Crear(fecha: default(DateOnly)));

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    public void Crear_ConMonedaNoSoportada_LanzaDomainException(int moneda) =>
        AssertError(
            "La moneda solo puede ser Bolivianos o Dolares.",
            () => Crear(moneda: (Moneda)moneda));
}