namespace CuentasService.Domain.Interfaces;

using CuentasService.Domain.Entities;

public interface IClienteReadModelRepository
{
    Task<ClienteReadModel?> GetByClienteIdAsync(int clienteId);
    Task<IEnumerable<ClienteReadModel>> GetAllAsync();
    Task AddOrUpdateAsync(ClienteReadModel model);
    Task<bool> ExistsAsync(int clienteId);
}
