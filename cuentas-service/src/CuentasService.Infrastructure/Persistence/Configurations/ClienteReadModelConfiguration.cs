using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CuentasService.Domain.Entities;

namespace CuentasService.Infrastructure.Persistence.Configurations;

public class ClienteReadModelConfiguration : IEntityTypeConfiguration<ClienteReadModel>
{
    public void Configure(EntityTypeBuilder<ClienteReadModel> builder)
    {
        builder.ToTable("ClientesReadModel");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();
        builder.Property(c => c.ClienteId).IsRequired();
        builder.HasIndex(c => c.ClienteId).IsUnique();
        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Identificacion).IsRequired().HasMaxLength(50);
        builder.Property(c => c.Estado).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();
        builder.Property(c => c.UpdatedAt).IsRequired();
        builder.Property(c => c.CreatedBy).HasMaxLength(100);
        builder.Property(c => c.UpdatedBy).HasMaxLength(100);
    }
}
