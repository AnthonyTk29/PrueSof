namespace CuentasService.Infrastructure.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using CuentasService.Domain.Entities;
using CuentasService.Domain.Interfaces;

public class MovimientoRepository : IMovimientoRepository
{
    private readonly CuentasDbContext _context;

    public MovimientoRepository(CuentasDbContext context)
    {
        _context = context;
    }

    public async Task<Movimiento?> GetByIdAsync(int id)
    {
        return await _context.Movimientos.FindAsync(id);
    }

    public async Task<IEnumerable<Movimiento>> GetAllAsync()
    {
        return await _context.Movimientos.ToListAsync();
    }

    public async Task<IEnumerable<Movimiento>> GetByCuentaIdAsync(int cuentaId)
    {
        return await _context.Movimientos.Where(m => m.CuentaId == cuentaId).ToListAsync();
    }

    public async Task<IEnumerable<Movimiento>> GetByCuentaIdAndDateRangeAsync(int cuentaId, DateTime fechaInicio, DateTime fechaFin)
    {
        return await _context.Movimientos
            .Where(m => m.CuentaId == cuentaId && m.Fecha >= fechaInicio && m.Fecha <= fechaFin)
            .OrderBy(m => m.Fecha)
            .ToListAsync();
    }

    public async Task AddAsync(Movimiento movimiento)
    {
        await _context.Movimientos.AddAsync(movimiento);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Movimiento movimiento)
    {
        _context.Movimientos.Update(movimiento);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var movimiento = await _context.Movimientos.FindAsync(id);
        if (movimiento != null)
        {
            _context.Movimientos.Remove(movimiento);
            await _context.SaveChangesAsync();
        }
    }
}
