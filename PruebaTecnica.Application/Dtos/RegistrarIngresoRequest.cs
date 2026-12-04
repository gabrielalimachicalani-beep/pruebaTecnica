using System.ComponentModel.DataAnnotations;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Dtos;

/// <summary>Datos para registrar un ingreso.</summary>
public record RegistrarIngresoRequest
{
    /// <summary>Usuario dueño del ingreso. Máximo 50 caracteres; no distingue mayúsculas.</summary>
    /// <example>ana</example>
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(50)]
    public string UsuarioId { get; init; } = string.Empty;

    /// <summary>Monto recibido. Mayor a cero y con máximo 2 decimales.</summary>
    /// <example>1500.50</example>
    [Range(0.01, 999999999.99, ErrorMessage = "El monto debe ser mayor a cero.")]
    public decimal Monto { get; init; }

    /// <summary>De qué se trata el ingreso.</summary>
    /// <example>Sueldo de noviembre</example>
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(200)]
    public string Descripcion { get; init; } = string.Empty;

    /// <summary>Fecha en que se recibió el ingreso (AAAA-MM-DD). No puede ser futura.</summary>
    /// <example>2026-12-01</example>
    public DateOnly Fecha { get; init; }

    /// <summary>De dónde proviene el ingreso: sueldo, freelance, venta, etc.</summary>
    /// <example>Sueldo</example>
    [Required(ErrorMessage = "El origen es obligatorio.")]
    [StringLength(50)]
    public string Origen { get; init; } = string.Empty;

    /// <summary>Moneda en que se recibió: Bolivianos o Dolares (también se aceptan BOB y USD).</summary>
    /// <example>Bolivianos</example>
    public Moneda Moneda { get; init; }
}