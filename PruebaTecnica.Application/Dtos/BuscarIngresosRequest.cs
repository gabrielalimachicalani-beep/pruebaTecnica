using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Application.Dtos;

/// <summary>Filtros para consultar el historial de un usuario por rango de fechas.</summary>
public record BuscarIngresosRequest
{
    /// <summary>Usuario cuyos ingresos se consultan.</summary>
    /// <example>ana</example>
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50)]
    public string UsuarioId { get; init; } = string.Empty;

    /// <summary>Fecha de inicio, inclusive (AAAA-MM-DD). Opcional.</summary>
    /// <example>2026-11-01</example>
    public DateOnly? Desde { get; init; }

    /// <summary>Fecha de fin, inclusive (AAAA-MM-DD). Opcional.</summary>
    /// <example>2026-11-30</example>
    public DateOnly? Hasta { get; init; }
}