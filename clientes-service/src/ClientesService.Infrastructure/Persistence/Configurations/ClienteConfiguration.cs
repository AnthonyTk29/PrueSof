using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ClientesService.Domain.Entities;

namespace ClientesService.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.ClienteId);
        builder.Property(c => c.ClienteId).ValueGeneratedOnAdd();

        builder.Ignore(c => c.Id);

        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Identificacion).IsRequired().HasMaxLength(50);
        builder.HasIndex(c => c.Identificacion).IsUnique();
        builder.Property(c => c.Genero).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Direccion).IsRequired().HasMaxLength(500);
        builder.Property(c => c.Telefono).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Contrasena).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Edad).IsRequired();
        builder.Property(c => c.Estado).IsRequired();

        builder.Property(c => c.CreatedAt).IsRequired();
        builder.Property(c => c.UpdatedAt).IsRequired();
        builder.Property(c => c.CreatedBy).HasMaxLength(100);
        builder.Property(c => c.UpdatedBy).HasMaxLength(100);
    }
}
