using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Dtos;

/// <summary>Balance consolidado de un usuario en un período y una moneda.</summary>
/// <param name="UsuarioId">Usuario consultado.</param>
/// <param name="Desde">Inicio del período.</param>
/// <param name="Hasta">Fin del período.</param>
/// <param name="Moneda">Moneda en la que se expresa el balance.</param>
/// <param name="CantidadIngresos">Ingresos encontrados en el período.</param>
/// <param name="SumaDirecta">Suma de los ingresos que ya estaban en la moneda pedida.</param>
/// <param name="SumaConvertida">Suma de los ingresos de la otra moneda, ya convertidos.</param>
/// <param name="TipoCambioUsdBob">Tasa usada (1 USD = X BOB). Es null si no hizo falta convertir.</param>
/// <param name="FechaTipoCambio">Momento en que la fuente actualizó la tasa.</param>
/// <param name="BalanceTotal">Total consolidado: suma directa más suma convertida.</param>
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