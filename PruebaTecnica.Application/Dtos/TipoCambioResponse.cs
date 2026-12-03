namespace PruebaTecnica.Application.Dtos;

public record TipoCambioResponse(
    string Base,
    string Target,
    decimal Tasa,
    DateTimeOffset FechaActualizacion,
    string Fuente);