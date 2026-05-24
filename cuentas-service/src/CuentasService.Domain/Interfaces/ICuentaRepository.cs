namespace CuentasService.Domain.Interfaces;

using CuentasService.Domain.Entities;

public interface ICuentaRepository
{
    Task<Cuenta?> GetByIdAsync(int id);
    Task<Cuenta?> GetByNumeroCuentaAsync(string numeroCuenta);
    Task<IEnumerable<Cuenta>> GetAllAsync();
    Task<IEnumerable<Cuenta>> GetByClienteIdAsync(int clienteId);
    Task AddAsync(Cuenta cuenta);
    Task UpdateAsync(Cuenta cuenta);
    Task DeleteAsync(int id);
}
