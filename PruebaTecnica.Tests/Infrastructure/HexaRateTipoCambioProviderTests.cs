using System.Net;
using PruebaTecnica.Application.Exceptions;
using PruebaTecnica.Infrastructure.ExternalServices;
using PruebaTecnica.Tests.Helpers;
using Xunit;

namespace PruebaTecnica.Tests;

public class HexaRateTipoCambioProviderTests
{
    private const string JsonValido =
        """{"status_code":200,"data":{"base":"USD","target":"BOB","mid":6.92,"unit":1,"timestamp":"2026-12-03T00:07:01.018Z"}}""";

    private static HexaRateTipoCambioProvider CrearProveedor(FakeHttpMessageHandler manejador)
    {
        var http = new HttpClient(manejador) { BaseAddress = new Uri("https://hexarate.paikama.co/") };
        return new HexaRateTipoCambioProvider(http);
    }

    [Fact]
    public async Task ObtenerTipoCambio_ConRespuestaValida_DevuelveLaTasa()
    {
        var proveedor = CrearProveedor(FakeHttpMessageHandler.Responde(HttpStatusCode.OK, JsonValido));

        var resultado = await proveedor.ObtenerTipoCambioAsync("USD", "BOB");

        Assert.Equal("USD", resultado.Base);
        Assert.Equal("BOB", resultado.Target);
        Assert.Equal(6.92m, resultado.Tasa);
        Assert.Equal("HexaRate", resultado.Fuente);
        Assert.Equal(DateTimeOffset.Parse("2026-12-03T00:07:01.018Z"), resultado.FechaActualizacion);
    }

    [Fact]
    public async Task ObtenerTipoCambio_LlamaALaRutaCorrecta()
    {
        var manejador = FakeHttpMessageHandler.Responde(HttpStatusCode.OK, JsonValido);

        await CrearProveedor(manejador).ObtenerTipoCambioAsync("USD", "BOB");

        Assert.Equal("/api/rates/USD/BOB/latest", manejador.UltimaPeticion!.RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task ObtenerTipoCambio_ConUnidadMayorAUno_DivideLaTasaPorLaUnidad()
    {
        const string json =
            """{"status_code":200,"data":{"base":"USD","target":"BOB","mid":692,"unit":100,"timestamp":"2026-12-03T00:07:01Z"}}""";
        var proveedor = CrearProveedor(FakeHttpMessageHandler.Responde(HttpStatusCode.OK, json));

        var resultado = await proveedor.ObtenerTipoCambioAsync("USD", "BOB");

        Assert.Equal(6.92m, resultado.Tasa);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task ObtenerTipoCambio_ConEstadoDeError_LanzaTipoCambioNoDisponible(HttpStatusCode estado)
    {
        var proveedor = CrearProveedor(FakeHttpMessageHandler.Responde(estado, "{}"));

        await Assert.ThrowsAsync<TipoCambioNoDisponibleException>(() =>
            proveedor.ObtenerTipoCambioAsync("USD", "BOB"));
    }

    [Theory]
    [InlineData("esto no es json")]
    [InlineData("{\"status_code\":200}")]
    [InlineData("{\"status_code\":200,\"data\":{\"base\":\"USD\",\"target\":\"BOB\",\"mid\":0,\"unit\":1,\"timestamp\":\"2026-12-03T00:07:01Z\"}}")]
    public async Task ObtenerTipoCambio_ConRespuestaInvalida_LanzaTipoCambioNoDisponible(string contenido)
    {
        var proveedor = CrearProveedor(FakeHttpMessageHandler.Responde(HttpStatusCode.OK, contenido));

        await Assert.ThrowsAsync<TipoCambioNoDisponibleException>(() =>
            proveedor.ObtenerTipoCambioAsync("USD", "BOB"));
    }

    [Fact]
    public async Task ObtenerTipoCambio_SinConexion_LanzaTipoCambioNoDisponible()
    {
        var proveedor = CrearProveedor(
            new FakeHttpMessageHandler(_ => throw new HttpRequestException("sin red")));

        await Assert.ThrowsAsync<TipoCambioNoDisponibleException>(() =>
            proveedor.ObtenerTipoCambioAsync("USD", "BOB"));
    }

    [Fact]
    public async Task ObtenerTipoCambio_SiSeAgotaElTiempo_LanzaTipoCambioNoDisponible()
    {
        var proveedor = CrearProveedor(
            new FakeHttpMessageHandler(_ => throw new TaskCanceledException("tiempo agotado")));

        await Assert.ThrowsAsync<TipoCambioNoDisponibleException>(() =>
            proveedor.ObtenerTipoCambioAsync("USD", "BOB"));
    }
}