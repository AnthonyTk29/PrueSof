using Microsoft.EntityFrameworkCore;
using ClientesService.Domain.Common;
using ClientesService.Domain.Entities;
using ClientesService.Infrastructure.Persistence.Configurations;

namespace ClientesService.Infrastructure.Persistence;

public class ClientesDbContext : DbContext
{
    public DbSet<Cliente> Clientes => Set<Cliente>();

    public ClientesDbContext(DbContextOptions<ClientesDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Ignore<Persona>();
        modelBuilder.ApplyConfiguration(new ClienteConfiguration());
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
