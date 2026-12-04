using System.ComponentModel.DataAnnotations;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Dtos;

/// <summary>Datos para generar el balance consolidado de un usuario.</summary>
public record ObtenerBalanceRequest
{
    /// <summary>Usuario cuyo balance se calcula.</summary>
    /// <example>carla</example>
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50)]
    public string UsuarioId { get; init; } = string.Empty;

    /// <summary>Inicio del período, inclusive (AAAA-MM-DD).</summary>
    /// <example>2026-12-01</example>
    public DateOnly Desde { get; init; }

    /// <summary>Fin del período, inclusive (AAAA-MM-DD).</summary>
    /// <example>2026-12-31</example>
    public DateOnly Hasta { get; init; }

    /// <summary>Moneda en la que se quiere ver el resultado: Bolivianos o Dolares (también BOB y USD).</summary>
    /// <example>Bolivianos</example>
    public Moneda Moneda { get; init; }
}