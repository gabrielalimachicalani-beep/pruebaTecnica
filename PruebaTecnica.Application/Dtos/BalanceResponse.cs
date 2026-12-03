using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Dtos;

public record BalanceResponse(
    string UsuarioId,
    DateOnly Desde,
    DateOnly Hasta,
    Moneda Moneda,
    int CantidadIngresos,
    decimal SumaDirecta,
    decimal SumaConvertida,
    decimal? TipoCambioUsdBob,
    DateTimeOffset? FechaTipoCambio,
    decimal BalanceTotal);