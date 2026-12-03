using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Application.Dtos;

public record BuscarIngresosRequest
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50)]
    public string UsuarioId { get; init; } = string.Empty;

    public DateOnly? Desde { get; init; }
    public DateOnly? Hasta { get; init; }
}