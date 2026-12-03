using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Exceptions;
using PruebaTecnica.Application.Interfaces;

namespace PruebaTecnica.Api.Controllers;

[ApiController]
[Route("api/tipo-cambio")]
public class TipoCambioController : ControllerBase
{
    private readonly ITipoCambioService _service;

    public TipoCambioController(ITipoCambioService service) => _service = service;

    [HttpGet("usd-bob")]
    [ProducesResponseType(typeof(TipoCambioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ObtenerUsdBob(CancellationToken cancellationToken)
    {
        try
        {
            var tipoCambio = await _service.ObtenerUsdBobAsync(cancellationToken);
            return Ok(tipoCambio);
        }
        catch (TipoCambioNoDisponibleException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = ex.Message });
        }
    }
}