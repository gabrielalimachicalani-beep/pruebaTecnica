using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Application.Dtos;

/// <summary>Datos para consultar un ingreso específico.</summary>
public record ConsultarIngresoRequest
{
    /// <summary>Identificador único del ingreso, devuelto al registrarlo.</summary>
    /// <example>3f2c8a1e-5b7d-4c0a-9e12-7a6b1d2c3e4f</example>
    public Guid Id { get; init; }

    /// <summary>Usuario dueño del ingreso.</summary>
    /// <example>pedro</example>
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50)]
    public string UsuarioId { get; init; } = string.Empty;
}