using ClientesService.Application.DTOs;

namespace ClientesService.Application.Interfaces;

public interface IClienteService
{
    Task<ClienteResponse?> GetByIdAsync(int clienteId);
    Task<IEnumerable<ClienteResponse>> GetAllAsync();
    Task<ClienteResponse> CreateAsync(ClienteCreateRequest request);
    Task<ClienteResponse> UpdateAsync(int clienteId, ClienteUpdateRequest request);
    Task<ClienteResponse> PatchEstadoAsync(int clienteId, bool estado);
    Task<ClienteResponse> DeleteAsync(int clienteId);
}
