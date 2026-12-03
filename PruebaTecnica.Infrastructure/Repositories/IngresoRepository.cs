using Microsoft.EntityFrameworkCore;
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

    public async Task<IReadOnlyList<Ingreso>> ObtenerPorRangoAsync(
        string usuarioId, DateOnly? desde, DateOnly? hasta)
    {
        var query = _db.Ingresos
            .AsNoTracking()
            .Where(i => i.UsuarioId == usuarioId);

        if (desde.HasValue)
            query = query.Where(i => i.Fecha >= desde.Value);
        if (hasta.HasValue)
            query = query.Where(i => i.Fecha <= hasta.Value);

        return await query
            .OrderByDescending(i => i.Fecha)
            .ThenBy(i => i.Id)
            .ToListAsync();
    }

    public async Task<Ingreso?> ObtenerPorIdAsync(Guid id, string usuarioId) =>
        await _db.Ingresos
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id && i.UsuarioId == usuarioId);
}