namespace PruebaTecnica.Application.Dtos;

/// <summary>Historial de ingresos de un usuario, del más reciente al más antiguo.</summary>
/// <param name="UsuarioId">Usuario consultado.</param>
/// <param name="Total">Cantidad de ingresos devueltos.</param>
/// <param name="Ingresos">Ingresos con todos sus detalles.</param>
public record HistorialIngresosResponse(
    string UsuarioId,
    int Total,
    IReadOnlyList<IngresoResponse> Ingresos);