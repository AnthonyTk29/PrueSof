namespace CuentasService.Application.Interfaces;

using CuentasService.Application.DTOs;

public interface IMovimientoService
{
    Task<MovimientoResponse?> GetByIdAsync(int id);
    Task<IEnumerable<MovimientoResponse>> GetAllAsync();
    Task<MovimientoResponse> CreateAsync(MovimientoCreateRequest request);
    Task<MovimientoResponse> UpdateAsync(int id, MovimientoUpdateRequest request);
    Task<MovimientoResponse> DeleteAsync(int id);
}
