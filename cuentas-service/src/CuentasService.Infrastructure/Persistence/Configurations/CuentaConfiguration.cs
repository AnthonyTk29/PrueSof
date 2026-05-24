using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CuentasService.Domain.Entities;

namespace CuentasService.Infrastructure.Persistence.Configurations;

public class CuentaConfiguration : IEntityTypeConfiguration<Cuenta>
{
    public void Configure(EntityTypeBuilder<Cuenta> builder)
    {
        builder.ToTable("Cuentas");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();
        builder.Property(c => c.NumeroCuenta).IsRequired().HasMaxLength(50);
        builder.HasIndex(c => c.NumeroCuenta).IsUnique();
        builder.Property(c => c.TipoCuenta).IsRequired().HasMaxLength(20);
        builder.Property(c => c.SaldoInicial).HasColumnType("decimal(18,2)");
        builder.Property(c => c.SaldoDisponible).HasColumnType("decimal(18,2)");
        builder.Property(c => c.Estado).IsRequired();
        builder.Property(c => c.ClienteId).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();
        builder.Property(c => c.UpdatedAt).IsRequired();
        builder.Property(c => c.CreatedBy).HasMaxLength(100);
        builder.Property(c => c.UpdatedBy).HasMaxLength(100);
    }
}
