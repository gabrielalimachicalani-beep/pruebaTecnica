using Moq;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Exceptions;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Application.Services;
using Xunit;

namespace PruebaTecnica.Tests;

public class TipoCambioServiceTests
{
    [Fact]
    public async Task ObtenerUsdBob_ConsultaAlProveedorConUsdYBob()
    {
        var esperado = new TipoCambioResponse("USD", "BOB", 6.92m, DateTimeOffset.UtcNow, "Prueba");
        var proveedor = new Mock<ITipoCambioProvider>();
        proveedor
            .Setup(p => p.ObtenerTipoCambioAsync("USD", "BOB", It.IsAny<CancellationToken>()))
            .ReturnsAsync(esperado);

        var resultado = await new TipoCambioService(proveedor.Object).ObtenerUsdBobAsync();

        Assert.Equal(esperado, resultado);
        proveedor.Verify(
            p => p.ObtenerTipoCambioAsync("USD", "BOB", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ObtenerUsdBob_SiElProveedorFalla_PropagaLaExcepcion()
    {
        var proveedor = new Mock<ITipoCambioProvider>();
        proveedor
            .Setup(p => p.ObtenerTipoCambioAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TipoCambioNoDisponibleException("fallo"));

        var servicio = new TipoCambioService(proveedor.Object);

        await Assert.ThrowsAsync<TipoCambioNoDisponibleException>(() => servicio.ObtenerUsdBobAsync());
    }
}