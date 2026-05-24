using Microsoft.EntityFrameworkCore;
using ClientesService.Domain.Entities;
using ClientesService.Domain.Interfaces;

namespace ClientesService.Infrastructure.Persistence.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly ClientesDbContext _context;

    public ClienteRepository(ClientesDbContext context)
    {
        _context = context;
    }

    public async Task<Cliente?> GetByIdAsync(int clienteId)
        => await _context.Clientes.FindAsync(clienteId);

    public async Task<Cliente?> GetByIdentificacionAsync(string identificacion)
        => await _context.Clientes.FirstOrDefaultAsync(c => c.Identificacion == identificacion);

    public async Task<IEnumerable<Cliente>> GetAllAsync()
        => await _context.Clientes.ToListAsync();

    public async Task AddAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int clienteId)
    {
        var cliente = await _context.Clientes.FindAsync(clienteId);
        if (cliente != null)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
    }
}
