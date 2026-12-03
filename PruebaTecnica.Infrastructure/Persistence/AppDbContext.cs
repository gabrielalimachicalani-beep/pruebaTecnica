using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Domain.Entities;

namespace PruebaTecnica.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ingreso> Ingresos => Set<Ingreso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ingreso>(e =>
        {
            e.ToTable("Ingresos");
            e.HasKey(x => x.Id);
            e.Property(x => x.UsuarioId).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.UsuarioId);
            e.Property(x => x.Monto).HasPrecision(18, 2);
            e.Property(x => x.Descripcion).HasMaxLength(200).IsRequired();
            e.Property(x => x.Origen).HasMaxLength(50).IsRequired();
            e.Property(x => x.Moneda).HasConversion<string>().HasMaxLength(20);
        });
    }
}