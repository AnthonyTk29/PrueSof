using Microsoft.AspNetCore.Mvc;
using ClientesService.Application.DTOs;
using ClientesService.Application.Interfaces;

namespace ClientesService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteResponse>>> GetAll()
    {
        var clientes = await _clienteService.GetAllAsync();
        return Ok(clientes);
    }

    [HttpGet("{clienteId}")]
    public async Task<ActionResult<ClienteResponse>> GetById(int clienteId)
    {
        var cliente = await _clienteService.GetByIdAsync(clienteId);
        if (cliente == null)
            return NotFound();
        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteResponse>> Create(ClienteCreateRequest request)
    {
        var cliente = await _clienteService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { clienteId = cliente.ClienteId }, cliente);
    }

    [HttpPut("{clienteId}")]
    public async Task<ActionResult<ClienteResponse>> Update(int clienteId, ClienteUpdateRequest request)
    {
        var cliente = await _clienteService.UpdateAsync(clienteId, request);
        return Ok(cliente);
    }

    [HttpPatch("{clienteId}/estado")]
    public async Task<ActionResult<ClienteResponse>> PatchEstado(int clienteId, [FromBody] bool estado)
    {
        var cliente = await _clienteService.PatchEstadoAsync(clienteId, estado);
        return Ok(cliente);
    }

    [HttpDelete("{clienteId}")]
    public async Task<ActionResult<ClienteResponse>> Delete(int clienteId)
    {
        var cliente = await _clienteService.DeleteAsync(clienteId);
        return Ok(cliente);
    }
}
