using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Interfaces;

namespace PruebaTecnica.Api.Controllers;

/// <summary>Registro y consulta de ingresos.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class IngresosController : ControllerBase
{
    private readonly IIngresoService _service;

    public IngresosController(IIngresoService service) => _service = service;

    /// <summary>Registra un ingreso para un usuario.</summary>
    /// <remarks>
    /// El sistema asigna a cada ingreso un identificador único (id), que se devuelve en la respuesta.
    /// El monto debe ser mayor a cero con máximo 2 decimales, la fecha no puede ser futura
    /// y la moneda solo puede ser Bolivianos o Dolares.
    /// </remarks>
    /// <param name="request">Datos del ingreso.</param>
    /// <response code="201">Ingreso registrado. Devuelve el ingreso con su identificador único.</response>
    /// <response code="400">Datos inválidos: monto, fecha, moneda, usuario, descripción u origen.</response>
    [HttpPost]
    [ProducesResponseType(typeof(IngresoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Registrar(RegistrarIngresoRequest request)
    {
        var ingreso = await _service.RegistrarAsync(request);
        return StatusCode(StatusCodes.Status201Created, ingreso);
    }

    /// <summary>Devuelve el historial completo de ingresos de un usuario.</summary>
    /// <remarks>
    /// Los ingresos vienen ordenados del más reciente al más antiguo.
    /// Si el usuario no tiene ingresos, devuelve total 0 y una lista vacía.
    /// </remarks>
    /// <param name="usuarioId">Usuario cuyos ingresos se consultan. Ejemplo: ana</param>
    /// <response code="200">Historial del usuario.</response>
    /// <response code="400">Falta el usuario.</response>
    [HttpGet]
    [ProducesResponseType(typeof(HistorialIngresosResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ObtenerHistorial([FromQuery] string usuarioId)
    {
        var historial = await _service.ObtenerHistorialAsync(usuarioId);
        return Ok(historial);
    }

    /// <summary>Devuelve los ingresos de un usuario dentro de un rango de fechas.</summary>
    /// <remarks>
    /// Las fechas desde y hasta son opcionales y ambos extremos son inclusivos.
    /// Si no se envía ninguna, devuelve todo el historial.
    /// </remarks>
    /// <param name="request">Usuario y rango de fechas.</param>
    /// <response code="200">Ingresos dentro del rango.</response>
    /// <response code="400">Falta el usuario, o la fecha de inicio es posterior a la de fin.</response>
    [HttpPost("buscar")]
    [ProducesResponseType(typeof(HistorialIngresosResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Buscar(BuscarIngresosRequest request)
    {
        var historial = await _service.BuscarAsync(request);
        return Ok(historial);
    }

    /// <summary>Consulta los detalles de un ingreso específico por su identificador.</summary>
    /// <remarks>
    /// Un usuario solo puede ver sus propios ingresos. Si el identificador no existe,
    /// o pertenece a otro usuario, responde que no se encontró.
    /// </remarks>
    /// <param name="request">Identificador del ingreso y usuario que lo consulta.</param>
    /// <response code="200">Ingreso con todos sus detalles.</response>
    /// <response code="400">Falta el identificador o el usuario.</response>
    /// <response code="404">No se encontró el ingreso.</response>
    [HttpPost("consultar")]
    [ProducesResponseType(typeof(IngresoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Consultar(ConsultarIngresoRequest request)
    {
        var ingreso = await _service.ConsultarAsync(request);

        return ingreso is null
            ? NotFound(new ErrorResponse($"No se encontró el ingreso con identificador {request.Id}."))
            : Ok(ingreso);
    }
}