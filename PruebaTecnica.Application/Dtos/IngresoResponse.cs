using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Dtos;

/// <summary>Un ingreso registrado, con todos sus detalles.</summary>
/// <param name="Id">Identificador único del ingreso.</param>
/// <param name="UsuarioId">Usuario dueño del ingreso.</param>
/// <param name="Monto">Monto recibido.</param>
/// <param name="Descripcion">De qué se trata el ingreso.</param>
/// <param name="Fecha">Fecha en que se recibió.</param>
/// <param name="Origen">De dónde proviene.</param>
/// <param name="Moneda">Moneda en que se recibió.</param>
public record IngresoResponse(
    Guid Id,
    string UsuarioId,
    decimal Monto,
    string Descripcion,
    DateOnly Fecha,
    string Origen,
    Moneda Moneda);