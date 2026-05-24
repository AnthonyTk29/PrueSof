using ClientesService.Domain.Entities;

namespace ClientesService.Domain.Interfaces;

public interface IClienteRepository
{
    Task<Cliente?> GetByIdAsync(int clienteId);
    Task<Cliente?> GetByIdentificacionAsync(string identificacion);
    Task<IEnumerable<Cliente>> GetAllAsync();
    Task AddAsync(Cliente cliente);
    Task UpdateAsync(Cliente cliente);
    Task DeleteAsync(int clienteId);
}
