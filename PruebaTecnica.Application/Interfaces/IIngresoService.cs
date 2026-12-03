using PruebaTecnica.Application.Dtos;

namespace PruebaTecnica.Application.Interfaces;

public interface IIngresoService
{
    Task<IngresoResponse> RegistrarAsync(RegistrarIngresoRequest request);
    Task<HistorialIngresosResponse> ObtenerHistorialAsync(string usuarioId);
    Task<HistorialIngresosResponse> BuscarAsync(BuscarIngresosRequest request);
}