namespace CuentasService.Application.Interfaces;

using CuentasService.Application.DTOs;

public interface IReporteService
{
    Task<ReporteResponse> GenerateReportAsync(int clienteId, DateTime fechaInicio, DateTime fechaFin);
}
