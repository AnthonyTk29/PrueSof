using Microsoft.AspNetCore.Mvc;
using CuentasService.Application.DTOs;
using CuentasService.Application.Interfaces;

namespace CuentasService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CuentasController : ControllerBase
{
    private readonly ICuentaService _cuentaService;

    public CuentasController(ICuentaService cuentaService)
    {
        _cuentaService = cuentaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cuentas = await _cuentaService.GetAllAsync();
        return Ok(cuentas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cuenta = await _cuentaService.GetByIdAsync(id);
        if (cuenta == null)
            return NotFound();
        return Ok(cuenta);
    }

    [HttpGet("numero/{numeroCuenta}")]
    public async Task<IActionResult> GetByNumeroCuenta(string numeroCuenta)
    {
        var cuenta = await _cuentaService.GetByNumeroCuentaAsync(numeroCuenta);
        if (cuenta == null)
            return NotFound();
        return Ok(cuenta);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CuentaCreateRequest request)
    {
        var cuenta = await _cuentaService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = cuenta.Id }, cuenta);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CuentaUpdateRequest request)
    {
        var cuenta = await _cuentaService.UpdateAsync(id, request);
        return Ok(cuenta);
    }

    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> PatchEstado(int id, [FromBody] bool estado)
    {
        var cuenta = await _cuentaService.PatchEstadoAsync(id, estado);
        return Ok(cuenta);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cuenta = await _cuentaService.DeleteAsync(id);
        return Ok(cuenta);
    }
}
