using CuentasService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CuentasService.Infrastructure.Persistence.Seeders;

public static class CuentasDbContextSeeder
{
    public static async Task SeedAsync(CuentasDbContext context)
    {
        if (await context.Cuentas.AnyAsync())
            return;

        var clientes = new List<ClienteReadModel>
        {
            new() { ClienteId = 1, Nombre = "Jose Lema",          Identificacion = "0101010101", Estado = true },
            new() { ClienteId = 2, Nombre = "Marianela Montalvo", Identificacion = "0202020202", Estado = true },
            new() { ClienteId = 3, Nombre = "Juan Osorio",        Identificacion = "0303030303", Estado = true }
        };
        context.ClientesReadModel.AddRange(clientes);

        var cuentas = new List<Cuenta>
        {
            new("478758", "AHORRO",    2000, true, 1),
            new("225487", "CORRIENTE", 100,  true, 2),
            new("495878", "AHORRO",    0,    true, 3),
            new("496825", "AHORRO",    540,  true, 2),
            new("585545", "CORRIENTE", 1000, true, 1)
        };
        context.Cuentas.AddRange(cuentas);
        await context.SaveChangesAsync();

        var movimientos = new List<Movimiento>
        {
            new(cuentas[0].Id, "478758", "RETIRO",   575, 1425),
            new(cuentas[1].Id, "225487", "DEPOSITO", 600, 700),
            new(cuentas[2].Id, "495878", "DEPOSITO", 150, 150),
            new(cuentas[3].Id, "496825", "RETIRO",   540, 0)
        };
        context.Movimientos.AddRange(movimientos);
        await context.SaveChangesAsync();

        cuentas[0].ActualizarSaldo(1425);
        cuentas[1].ActualizarSaldo(700);
        cuentas[2].ActualizarSaldo(150);
        cuentas[3].ActualizarSaldo(0);

        await context.SaveChangesAsync();
    }
}
