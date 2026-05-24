namespace CuentasService.Infrastructure.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using CuentasService.Domain.Entities;
using CuentasService.Domain.Interfaces;

public class ClienteReadModelRepository : IClienteReadModelRepository
{
    private readonly CuentasDbContext _context;

    public ClienteReadModelRepository(CuentasDbContext context)
    {
        _context = context;
    }

    public async Task<ClienteReadModel?> GetByClienteIdAsync(int clienteId)
    {
        return await _context.ClientesReadModel.FirstOrDefaultAsync(c => c.ClienteId == clienteId);
    }

    public async Task<IEnumerable<ClienteReadModel>> GetAllAsync()
    {
        return await _context.ClientesReadModel.ToListAsync();
    }

    public async Task AddOrUpdateAsync(ClienteReadModel model)
    {
        var existing = await _context.ClientesReadModel.FirstOrDefaultAsync(c => c.ClienteId == model.ClienteId);
        if (existing != null)
        {
            existing.Nombre = model.Nombre;
            existing.Identificacion = model.Identificacion;
            existing.Estado = model.Estado;
        }
        else
        {
            await _context.ClientesReadModel.AddAsync(model);
        }
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int clienteId)
    {
        return await _context.ClientesReadModel.AnyAsync(c => c.ClienteId == clienteId);
    }
}
