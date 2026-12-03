using PruebaTecnica.Domain.Enums;
using PruebaTecnica.Domain.Exceptions;

namespace PruebaTecnica.Domain.Entities;

public class Ingreso
{
    public Guid Id { get; private set; }
    public string UsuarioId { get; private set; } = string.Empty;
    public decimal Monto { get; private set; }
    public string Descripcion { get; private set; } = string.Empty;
    public DateOnly Fecha { get; private set; }
    public string Origen { get; private set; } = string.Empty;
    public Moneda Moneda { get; private set; }

    private Ingreso() { } // requerido por EF Core

    public Ingreso(string usuarioId, decimal monto, string descripcion, DateOnly fecha, string origen, Moneda moneda)
    {
        if (string.IsNullOrWhiteSpace(usuarioId))
            throw new DomainException("El usuario es obligatorio.");
        if (monto <= 0)
            throw new DomainException("El monto debe ser mayor a cero.");
        if (decimal.Round(monto, 2) != monto)
            throw new DomainException("El monto admite como máximo 2 decimales.");
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new DomainException("La descripción es obligatoria.");
        if (string.IsNullOrWhiteSpace(origen))
            throw new DomainException("El origen es obligatorio.");
        if (fecha == default)
            throw new DomainException("La fecha es obligatoria.");
        if (fecha > DateOnly.FromDateTime(DateTime.Today))
            throw new DomainException("La fecha no puede ser futura.");
        if (!Enum.IsDefined(moneda))
            throw new DomainException("La moneda solo puede ser Bolivianos o Dolares.");

        Id = Guid.NewGuid();
        UsuarioId = usuarioId.Trim().ToLowerInvariant();
        Monto = monto;
        Descripcion = descripcion.Trim();
        Fecha = fecha;
        Origen = origen.Trim();
        Moneda = moneda;
    }
}