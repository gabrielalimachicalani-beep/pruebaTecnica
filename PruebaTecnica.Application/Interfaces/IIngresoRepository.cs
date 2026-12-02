using PruebaTecnica.Domain.Entities;

namespace PruebaTecnica.Application.Interfaces;

public interface IIngresoRepository
{
    Task AgregarAsync(Ingreso ingreso);
}