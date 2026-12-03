using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Domain.Exceptions;

namespace PruebaTecnica.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngresosController : ControllerBase
{
    private readonly IIngresoService _service;

    public IngresosController(IIngresoService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(typeof(IngresoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Registrar(RegistrarIngresoRequest request)
    {
        try
        {
            var ingreso = await _service.RegistrarAsync(request);
            return Created($"/api/ingresos/{ingreso.Id}", ingreso);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(HistorialIngresosResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ObtenerHistorial([FromQuery] string usuarioId)
    {
        try
        {
            var historial = await _service.ObtenerHistorialAsync(usuarioId);
            return Ok(historial);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("buscar")]
    [ProducesResponseType(typeof(HistorialIngresosResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Buscar(BuscarIngresosRequest request)
    {
        try
        {
            var historial = await _service.BuscarAsync(request);
            return Ok(historial);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("consultar")]
    [ProducesResponseType(typeof(IngresoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Consultar(ConsultarIngresoRequest request)
    {
        try
        {
            var ingreso = await _service.ConsultarAsync(request);

            return ingreso is null
                ? NotFound(new { error = $"No se encontró el ingreso con identificador {request.Id}." })
                : Ok(ingreso);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}