using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Domain.Entities;
using PruebaTecnica.Infrastructure.Persistence;

namespace PruebaTecnica.Infrastructure.Repositories;

public class IngresoRepository : IIngresoRepository
{
    private readonly AppDbContext _db;

    public IngresoRepository(AppDbContext db) => _db = db;

    public async Task AgregarAsync(Ingreso ingreso)
    {
        _db.Ingresos.Add(ingreso);
        await _db.SaveChangesAsync();
    }
}