using System.ComponentModel.DataAnnotations;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Dtos;

public record ObtenerBalanceRequest
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50)]
    public string UsuarioId { get; init; } = string.Empty;

    public DateOnly Desde { get; init; }
    public DateOnly Hasta { get; init; }
    public Moneda Moneda { get; init; }
}