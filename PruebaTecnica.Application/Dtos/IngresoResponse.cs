using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Dtos;

public record IngresoResponse(
    Guid Id,
    string UsuarioId,
    decimal Monto,
    string Descripcion,
    DateOnly Fecha,
    string Origen,
    Moneda Moneda);