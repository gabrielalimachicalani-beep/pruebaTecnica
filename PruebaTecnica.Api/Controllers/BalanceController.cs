using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Exceptions;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Domain.Exceptions;

namespace PruebaTecnica.Api.Controllers;

[ApiController]
[Route("api/balance")]
public class BalanceController : ControllerBase
{
    private readonly IBalanceService _service;

    public BalanceController(IBalanceService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(typeof(BalanceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ObtenerBalance(
        ObtenerBalanceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var balance = await _service.ObtenerBalanceAsync(request, cancellationToken);
            return Ok(balance);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (TipoCambioNoDisponibleException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = ex.Message });
        }
    }
}