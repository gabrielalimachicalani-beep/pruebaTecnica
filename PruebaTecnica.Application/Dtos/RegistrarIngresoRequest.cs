using System.ComponentModel.DataAnnotations;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Dtos;

public record RegistrarIngresoRequest
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50)]
    public string UsuarioId { get; init; } = string.Empty;

    [Range(0.01, 999999999.99, ErrorMessage = "El monto debe ser mayor a cero.")]
    public decimal Monto { get; init; }

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(200)]
    public string Descripcion { get; init; } = string.Empty;

    public DateOnly Fecha { get; init; }

    [Required(ErrorMessage = "El origen es obligatorio.")]
    [StringLength(50)]
    public string Origen { get; init; } = string.Empty;

    public Moneda Moneda { get; init; }
}