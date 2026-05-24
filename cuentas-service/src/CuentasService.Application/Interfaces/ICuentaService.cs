namespace CuentasService.Application.Interfaces;

using CuentasService.Application.DTOs;

public interface ICuentaService
{
    Task<CuentaResponse?> GetByIdAsync(int id);
    Task<CuentaResponse?> GetByNumeroCuentaAsync(string numeroCuenta);
    Task<IEnumerable<CuentaResponse>> GetAllAsync();
    Task<CuentaResponse> CreateAsync(CuentaCreateRequest request);
    Task<CuentaResponse> UpdateAsync(int id, CuentaUpdateRequest request);
    Task<CuentaResponse> PatchEstadoAsync(int id, bool estado);
    Task<CuentaResponse> DeleteAsync(int id);
}
