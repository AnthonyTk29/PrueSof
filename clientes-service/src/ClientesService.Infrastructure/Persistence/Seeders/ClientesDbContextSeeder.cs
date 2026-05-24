using ClientesService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClientesService.Infrastructure.Persistence.Seeders;

public static class ClientesDbContextSeeder
{
    public static async Task SeedAsync(ClientesDbContext context)
    {
        if (await context.Clientes.AnyAsync())
            return;

        context.Clientes.AddRange(
            new Cliente("Jose Lema", "Masculino", 35, "0101010101", "Otavalo sn y principal", "098254785", "1234", true),
            new Cliente("Marianela Montalvo", "Femenino", 32, "0202020202", "Amazonas y NNUU", "097548965", "5678", true),
            new Cliente("Juan Osorio", "Masculino", 28, "0303030303", "13 junio y Equinoccial", "098874587", "1245", true)
        );

        await context.SaveChangesAsync();
    }
}
