using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Interfaces;

namespace PruebaTecnica.Api.Controllers;

/// <summary>Tipo de cambio entre dólares y bolivianos.</summary>
[ApiController]
[Route("api/tipo-cambio")]
[Produces("application/json")]
public class TipoCambioController : ControllerBase
{
    private readonly ITipoCambioService _service;

    public TipoCambioController(ITipoCambioService service) => _service = service;

    /// <summary>Obtiene el tipo de cambio vigente USD/BOB.</summary>
    /// <remarks>
    /// Consulta la API externa HexaRate. La tasa indica cuántos bolivianos equivalen a 1 dólar
    /// y cambia con el tiempo.
    /// </remarks>
    /// <response code="200">Tasa vigente.</response>
    /// <response code="503">La fuente externa no está disponible.</response>
    [HttpGet("usd-bob")]
    [ProducesResponseType(typeof(TipoCambioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ObtenerUsdBob(CancellationToken cancellationToken)
    {
        var tipoCambio = await _service.ObtenerUsdBobAsync(cancellationToken);
        return Ok(tipoCambio);
    }
}