namespace CuentasService.Domain.Interfaces;

using CuentasService.Domain.Entities;

public interface IMovimientoRepository
{
    Task<Movimiento?> GetByIdAsync(int id);
    Task<IEnumerable<Movimiento>> GetAllAsync();
    Task<IEnumerable<Movimiento>> GetByCuentaIdAsync(int cuentaId);
    Task<IEnumerable<Movimiento>> GetByCuentaIdAndDateRangeAsync(int cuentaId, DateTime fechaInicio, DateTime fechaFin);
    Task AddAsync(Movimiento movimiento);
    Task UpdateAsync(Movimiento movimiento);
    Task DeleteAsync(int id);
}
