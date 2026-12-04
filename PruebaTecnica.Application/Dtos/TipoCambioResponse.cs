namespace PruebaTecnica.Application.Dtos;

/// <summary>Tipo de cambio vigente entre dos monedas.</summary>
/// <param name="Base">Moneda de origen.</param>
/// <param name="Target">Moneda de destino.</param>
/// <param name="Tasa">Cuántas unidades de la moneda de destino equivalen a 1 de la de origen.</param>
/// <param name="FechaActualizacion">Momento en que la fuente actualizó la tasa.</param>
/// <param name="Fuente">Proveedor del dato.</param>
public record TipoCambioResponse(
    string Base,
    string Target,
    decimal Tasa,
    DateTimeOffset FechaActualizacion,
    string Fuente);