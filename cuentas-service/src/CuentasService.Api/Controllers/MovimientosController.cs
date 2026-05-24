using Microsoft.AspNetCore.Mvc;
using CuentasService.Application.DTOs;
using CuentasService.Application.Interfaces;

namespace CuentasService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovimientosController : ControllerBase
{
    private readonly IMovimientoService _movimientoService;

    public MovimientosController(IMovimientoService movimientoService)
    {
        _movimientoService = movimientoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var movimientos = await _movimientoService.GetAllAsync();
        return Ok(movimientos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var movimiento = await _movimientoService.GetByIdAsync(id);
        if (movimiento == null)
            return NotFound();
        return Ok(movimiento);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MovimientoCreateRequest request)
    {
        var movimiento = await _movimientoService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = movimiento.Id }, movimiento);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] MovimientoUpdateRequest request)
    {
        var movimiento = await _movimientoService.UpdateAsync(id, request);
        return Ok(movimiento);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var movimiento = await _movimientoService.DeleteAsync(id);
        return Ok(movimiento);
    }
}
