using Microsoft.EntityFrameworkCore;
using CuentasService.Domain.Common;
using CuentasService.Domain.Entities;
using CuentasService.Infrastructure.Persistence.Configurations;

namespace CuentasService.Infrastructure.Persistence;

public class CuentasDbContext : DbContext
{
    public CuentasDbContext(DbContextOptions<CuentasDbContext> options) : base(options) { }

    public DbSet<Cuenta> Cuentas { get; set; }
    public DbSet<Movimiento> Movimientos { get; set; }
    public DbSet<ClienteReadModel> ClientesReadModel { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CuentaConfiguration());
        modelBuilder.ApplyConfiguration(new MovimientoConfiguration());
        modelBuilder.ApplyConfiguration(new ClienteReadModelConfiguration());
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SetAuditFields()
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
                entry.Property(nameof(AuditableEntity.CreatedAt)).IsModified = false;
            }
        }
    }
}
