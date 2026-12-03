using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Application.Dtos;

public record ConsultarIngresoRequest
{
    public Guid Id { get; init; }

    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50)]
    public string UsuarioId { get; init; } = string.Empty;
}