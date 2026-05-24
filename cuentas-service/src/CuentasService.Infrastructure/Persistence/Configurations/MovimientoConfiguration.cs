using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CuentasService.Domain.Entities;

namespace CuentasService.Infrastructure.Persistence.Configurations;

public class MovimientoConfiguration : IEntityTypeConfiguration<Movimiento>
{
    public void Configure(EntityTypeBuilder<Movimiento> builder)
    {
        builder.ToTable("Movimientos");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedOnAdd();
        builder.Property(m => m.CuentaId).IsRequired();
        builder.Property(m => m.NumeroCuenta).IsRequired().HasMaxLength(50);
        builder.Property(m => m.Fecha).IsRequired();
        builder.Property(m => m.TipoMovimiento).IsRequired().HasMaxLength(20);
        builder.Property(m => m.Valor).HasColumnType("decimal(18,2)");
        builder.Property(m => m.Saldo).HasColumnType("decimal(18,2)");
        builder.Property(m => m.CreatedAt).IsRequired();
        builder.Property(m => m.UpdatedAt).IsRequired();
        builder.Property(m => m.CreatedBy).HasMaxLength(100);
        builder.Property(m => m.UpdatedBy).HasMaxLength(100);
        builder.HasOne<Cuenta>().WithMany().HasForeignKey(m => m.CuentaId).OnDelete(DeleteBehavior.Restrict);
    }
}
