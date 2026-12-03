namespace PruebaTecnica.Application.Dtos;

public record HistorialIngresosResponse(
    string UsuarioId,
    int Total,
    IReadOnlyList<IngresoResponse> Ingresos);