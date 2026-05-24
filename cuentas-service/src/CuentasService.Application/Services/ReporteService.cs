namespace CuentasService.Application.Services;

using CuentasService.Application.DTOs;
using CuentasService.Application.Interfaces;
using CuentasService.Domain.Interfaces;

public class ReporteService : IReporteService
{
    private readonly ICuentaRepository _cuentaRepository;
    private readonly IMovimientoRepository _movimientoRepository;
    private readonly IClienteReadModelRepository _clienteReadModelRepository;

    public ReporteService(
        ICuentaRepository cuentaRepository,
        IMovimientoRepository movimientoRepository,
        IClienteReadModelRepository clienteReadModelRepository)
    {
        _cuentaRepository = cuentaRepository;
        _movimientoRepository = movimientoRepository;
        _clienteReadModelRepository = clienteReadModelRepository;
    }
    
    public async Task<ReporteResponse> GenerateReportAsync(int clienteId, DateTime fechaInicio, DateTime fechaFin)
    {
        fechaInicio = DateTime.SpecifyKind(fechaInicio.Date, DateTimeKind.Utc);
        fechaFin = DateTime.SpecifyKind(fechaFin.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);

        var cliente = await _clienteReadModelRepository.GetByClienteIdAsync(clienteId);
        if (cliente == null)
            throw new KeyNotFoundException($"Cliente con Id {clienteId} no encontrado");

        var cuentas = await _cuentaRepository.GetByClienteIdAsync(clienteId);

        var cuentasReporte = new List<CuentaReporteDto>();

        foreach (var cuenta in cuentas)
        {
            var movimientos = await _movimientoRepository.GetByCuentaIdAndDateRangeAsync(cuenta.Id, fechaInicio, fechaFin);

            var movimientosReporte = movimientos.Select(m => new MovimientoReporteDto(
                m.Fecha,
                m.TipoMovimiento,
                m.Valor,
                m.Saldo
            )).ToList();

            cuentasReporte.Add(new CuentaReporteDto(
                cuenta.NumeroCuenta,
                cuenta.TipoCuenta,
                cuenta.SaldoInicial,
                cuenta.Estado,
                cuenta.SaldoDisponible,
                movimientosReporte
            ));
        }

        return new ReporteResponse(
            clienteId,
            cliente.Nombre,
            fechaInicio,
            fechaFin,
            cuentasReporte
        );
    }
}
