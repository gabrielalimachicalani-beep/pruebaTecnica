using PruebaTecnica.Domain.Entities;

namespace PruebaTecnica.Application.Interfaces;

public interface IIngresoRepository
{
    Task AgregarAsync(Ingreso ingreso);
    Task<IReadOnlyList<Ingreso>> ObtenerPorRangoAsync(string usuarioId, DateOnly? desde, DateOnly? hasta);
    Task<Ingreso?> ObtenerPorIdAsync(Guid id, string usuarioId);
}