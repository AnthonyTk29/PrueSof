namespace CuentasService.Application.Services;

using CuentasService.Application.DTOs;
using CuentasService.Application.Interfaces;
using CuentasService.Application.Mappers;
using CuentasService.Domain.Entities;
using CuentasService.Domain.Exceptions;
using CuentasService.Domain.Interfaces;

public class CuentaService : ICuentaService
{
    private readonly ICuentaRepository _cuentaRepository;
    private readonly IClienteReadModelRepository _clienteReadModelRepository;

    public CuentaService(ICuentaRepository cuentaRepository, IClienteReadModelRepository clienteReadModelRepository)
    {
        _cuentaRepository = cuentaRepository;
        _clienteReadModelRepository = clienteReadModelRepository;
    }

    public async Task<CuentaResponse?> GetByIdAsync(int id)
    {
        var cuenta = await _cuentaRepository.GetByIdAsync(id);
        return cuenta?.ToResponse();
    }

    public async Task<CuentaResponse?> GetByNumeroCuentaAsync(string numeroCuenta)
    {
        var cuenta = await _cuentaRepository.GetByNumeroCuentaAsync(numeroCuenta);
        return cuenta?.ToResponse();
    }

    public async Task<IEnumerable<CuentaResponse>> GetAllAsync()
    {
        var cuentas = await _cuentaRepository.GetAllAsync();
        return cuentas.Select(c => c.ToResponse());
    }

    public async Task<CuentaResponse> CreateAsync(CuentaCreateRequest request)
    {
        var clienteExists = await _clienteReadModelRepository.ExistsAsync(request.ClienteId);
        if (!clienteExists)
            throw new DomainException($"El cliente con Id {request.ClienteId} no existe");

        var existingCuenta = await _cuentaRepository.GetByNumeroCuentaAsync(request.NumeroCuenta);
        if (existingCuenta != null)
            throw new DomainException($"Ya existe una cuenta con el número {request.NumeroCuenta}");

        var cuenta = request.ToEntity();
        await _cuentaRepository.AddAsync(cuenta);
        return cuenta.ToResponse();
    }

    public async Task<CuentaResponse> UpdateAsync(int id, CuentaUpdateRequest request)
    {
        var cuenta = await _cuentaRepository.GetByIdAsync(id);
        if (cuenta == null)
            throw new KeyNotFoundException($"Cuenta con Id {id} no encontrada");

        var clienteExists = await _clienteReadModelRepository.ExistsAsync(request.ClienteId);
        if (!clienteExists)
            throw new DomainException($"El cliente con Id {request.ClienteId} no existe");

        var cuentaMismoNumero = await _cuentaRepository.GetByNumeroCuentaAsync(request.NumeroCuenta);
        if (cuentaMismoNumero != null && cuentaMismoNumero.Id != id)
            throw new DomainException($"Ya existe una cuenta con el número {request.NumeroCuenta}");

        cuenta.SetNumeroCuenta(request.NumeroCuenta);
        cuenta.SetTipoCuenta(request.TipoCuenta);
        cuenta.ActualizarSaldo(request.SaldoInicial);
        if (request.Estado)
            cuenta.Activar();
        else
            cuenta.Desactivar();

        await _cuentaRepository.UpdateAsync(cuenta);
        return cuenta.ToResponse();
    }

    public async Task<CuentaResponse> PatchEstadoAsync(int id, bool estado)
    {
        var cuenta = await _cuentaRepository.GetByIdAsync(id);
        if (cuenta == null)
            throw new KeyNotFoundException($"Cuenta con Id {id} no encontrada");

        if (estado)
            cuenta.Activar();
        else
            cuenta.Desactivar();

        await _cuentaRepository.UpdateAsync(cuenta);
        return cuenta.ToResponse();
    }

    public async Task<CuentaResponse> DeleteAsync(int id)
    {
        var cuenta = await _cuentaRepository.GetByIdAsync(id);
        if (cuenta == null)
            throw new KeyNotFoundException($"Cuenta con Id {id} no encontrada");

        await _cuentaRepository.DeleteAsync(id);
        return cuenta.ToResponse();
    }
}
