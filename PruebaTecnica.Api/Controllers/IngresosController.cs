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
}