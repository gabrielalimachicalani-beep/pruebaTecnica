using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Interfaces;

namespace PruebaTecnica.Api.Controllers;

/// <summary>Reporte de balance consolidado.</summary>
[ApiController]
[Route("api/balance")]
[Produces("application/json")]
public class BalanceController : ControllerBase
{
    private readonly IBalanceService _service;

    public BalanceController(IBalanceService service) => _service = service;

    /// <summary>Calcula el balance total de un usuario en un período y en la moneda elegida.</summary>
    /// <remarks>
    /// Filtra los ingresos del período (extremos inclusivos) y suma los que ya están en la moneda pedida.
    /// Los de la otra moneda se convierten con el tipo de cambio actual: dólares a bolivianos multiplicando
    /// por la tasa, y bolivianos a dólares dividiendo entre la tasa. Solo se consulta el tipo de cambio
    /// si hay ingresos que convertir.
    /// </remarks>
    /// <param name="request">Usuario, período y moneda del resultado.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <response code="200">Balance consolidado.</response>
    /// <response code="400">Faltan datos o el período es inválido.</response>
    /// <response code="503">Hay ingresos por convertir y la fuente del tipo de cambio no está disponible.</response>
    [HttpPost]
    [ProducesResponseType(typeof(BalanceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ObtenerBalance(
        ObtenerBalanceRequest request, CancellationToken cancellationToken)
    {
        var balance = await _service.ObtenerBalanceAsync(request, cancellationToken);
        return Ok(balance);
    }
}