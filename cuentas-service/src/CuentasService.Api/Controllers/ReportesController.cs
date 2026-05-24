using Microsoft.AspNetCore.Mvc;
using CuentasService.Application.Interfaces;

namespace CuentasService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly IReporteService _reporteService;

    public ReportesController(IReporteService reporteService)
    {
        _reporteService = reporteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetReport(
        [FromQuery] int clienteId,
        [FromQuery] DateTime fechaInicio,
        [FromQuery] DateTime fechaFin)
    {
        var reporte = await _reporteService.GenerateReportAsync(clienteId, fechaInicio, fechaFin);
        return Ok(reporte);
    }
}
