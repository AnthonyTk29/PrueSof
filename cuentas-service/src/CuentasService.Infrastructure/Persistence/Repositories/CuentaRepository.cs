namespace CuentasService.Infrastructure.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using CuentasService.Domain.Entities;
using CuentasService.Domain.Interfaces;

public class CuentaRepository : ICuentaRepository
{
    private readonly CuentasDbContext _context;

    public CuentaRepository(CuentasDbContext context)
    {
        _context = context;
    }

    public async Task<Cuenta?> GetByIdAsync(int id)
    {
        return await _context.Cuentas.FindAsync(id);
    }

    public async Task<Cuenta?> GetByNumeroCuentaAsync(string numeroCuenta)
    {
        return await _context.Cuentas.FirstOrDefaultAsync(c => c.NumeroCuenta == numeroCuenta);
    }

    public async Task<IEnumerable<Cuenta>> GetAllAsync()
    {
        return await _context.Cuentas.ToListAsync();
    }

    public async Task<IEnumerable<Cuenta>> GetByClienteIdAsync(int clienteId)
    {
        return await _context.Cuentas.Where(c => c.ClienteId == clienteId).ToListAsync();
    }

    public async Task AddAsync(Cuenta cuenta)
    {
        await _context.Cuentas.AddAsync(cuenta);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Cuenta cuenta)
    {
        _context.Cuentas.Update(cuenta);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var cuenta = await _context.Cuentas.FindAsync(id);
        if (cuenta != null)
        {
            _context.Cuentas.Remove(cuenta);
            await _context.SaveChangesAsync();
        }
    }
}
