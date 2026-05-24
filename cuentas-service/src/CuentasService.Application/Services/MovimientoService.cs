namespace CuentasService.Application.Services;

using CuentasService.Application.DTOs;
using CuentasService.Application.Interfaces;
using CuentasService.Application.Mappers;
using CuentasService.Domain.Entities;
using CuentasService.Domain.Exceptions;
using CuentasService.Domain.Interfaces;

public class MovimientoService : IMovimientoService
{
    private readonly IMovimientoRepository _movimientoRepository;
    private readonly ICuentaRepository _cuentaRepository;

    public MovimientoService(IMovimientoRepository movimientoRepository, ICuentaRepository cuentaRepository)
    {
        _movimientoRepository = movimientoRepository;
        _cuentaRepository = cuentaRepository;
    }

    public async Task<MovimientoResponse?> GetByIdAsync(int id)
    {
        var movimiento = await _movimientoRepository.GetByIdAsync(id);
        return movimiento?.ToResponse();
    }

    public async Task<IEnumerable<MovimientoResponse>> GetAllAsync()
    {
        var movimientos = await _movimientoRepository.GetAllAsync();
        return movimientos.Select(m => m.ToResponse());
    }

    public async Task<MovimientoResponse> CreateAsync(MovimientoCreateRequest request)
    {
        if (request.Valor == 0)
            throw new DomainException("El valor del movimiento no puede ser cero");

        var cuenta = await _cuentaRepository.GetByNumeroCuentaAsync(request.NumeroCuenta);
        if (cuenta == null)
            throw new KeyNotFoundException($"Cuenta con número {request.NumeroCuenta} no encontrada");

        if (!cuenta.Estado)
            throw new DomainException("La cuenta se encuentra inactiva");

        var nuevoSaldo = cuenta.SaldoDisponible + request.Valor;

        if (request.Valor < 0 && nuevoSaldo < 0)
            throw new SaldoNoDisponibleException();

        Movimiento movimiento;
        if (request.Valor > 0)
            movimiento = request.ToDeposito(cuenta.Id, nuevoSaldo);
        else
            movimiento = request.ToRetiro(cuenta.Id, nuevoSaldo);

        cuenta.ActualizarSaldo(nuevoSaldo);

        await _cuentaRepository.UpdateAsync(cuenta);
        await _movimientoRepository.AddAsync(movimiento);

        return movimiento.ToResponse();
    }

    public async Task<MovimientoResponse> UpdateAsync(int id, MovimientoUpdateRequest request)
    {
        var movimiento = await _movimientoRepository.GetByIdAsync(id);
        if (movimiento == null)
            throw new KeyNotFoundException($"Movimiento con Id {id} no encontrado");

        var cuenta = await _cuentaRepository.GetByNumeroCuentaAsync(request.NumeroCuenta);
        if (cuenta == null)
            throw new KeyNotFoundException($"Cuenta con número {request.NumeroCuenta} no encontrada");

        if (request.Valor == 0)
            throw new DomainException("El valor del movimiento no puede ser cero");

        var diff = request.Valor - movimiento.Valor;
        var nuevoSaldo = cuenta.SaldoDisponible + diff;

        if (nuevoSaldo < 0)
            throw new SaldoNoDisponibleException();

        cuenta.ActualizarSaldo(nuevoSaldo);

        var updatedMovimiento = new Movimiento(cuenta.Id, request.NumeroCuenta, request.TipoMovimiento, request.Valor, nuevoSaldo);

        await _cuentaRepository.UpdateAsync(cuenta);
        await _movimientoRepository.UpdateAsync(updatedMovimiento);

        return updatedMovimiento.ToResponse();
    }

    public async Task<MovimientoResponse> DeleteAsync(int id)
    {
        var movimiento = await _movimientoRepository.GetByIdAsync(id);
        if (movimiento == null)
            throw new KeyNotFoundException($"Movimiento con Id {id} no encontrada");

        var cuenta = await _cuentaRepository.GetByIdAsync(movimiento.CuentaId);
        if (cuenta != null)
        {
            var nuevoSaldo = cuenta.SaldoDisponible - movimiento.Valor;
            cuenta.ActualizarSaldo(nuevoSaldo);
            await _cuentaRepository.UpdateAsync(cuenta);
        }

        var response = movimiento.ToResponse();
        await _movimientoRepository.DeleteAsync(id);
        return response;
    }
}
