using ClientesService.Domain.Entities;
using ClientesService.Domain.Exceptions;
using ClientesService.Domain.Interfaces;
using ClientesService.Application.DTOs;
using ClientesService.Application.Interfaces;
using ClientesService.Application.Mappers;
using FluentValidation;

namespace ClientesService.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;
    private readonly IClienteEventPublisher _eventPublisher;
    private readonly IValidator<ClienteCreateRequest> _createValidator;
    private readonly IValidator<ClienteUpdateRequest> _updateValidator;

    public ClienteService(
        IClienteRepository repository,
        IClienteEventPublisher eventPublisher,
        IValidator<ClienteCreateRequest> createValidator,
        IValidator<ClienteUpdateRequest> updateValidator)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<ClienteResponse?> GetByIdAsync(int clienteId)
    {
        var cliente = await _repository.GetByIdAsync(clienteId);
        return cliente?.ToResponse();
    }

    public async Task<IEnumerable<ClienteResponse>> GetAllAsync()
    {
        var clientes = await _repository.GetAllAsync();
        return clientes.Select(c => c.ToResponse());
    }

    public async Task<ClienteResponse> CreateAsync(ClienteCreateRequest request)
    {
        await _createValidator.ValidateAndThrowAsync(request);

        var cliente = new Cliente(
            request.Nombre,
            request.Genero,
            request.Edad,
            request.Identificacion,
            request.Direccion,
            request.Telefono,
            request.Contrasena,
            request.Estado
        );

        cliente.Validate();
        await _repository.AddAsync(cliente);

        var payload = cliente.ToEventPayload("ClienteCreado");
        await _eventPublisher.PublishCreatedAsync(payload);

        return cliente.ToResponse();
    }

    public async Task<ClienteResponse> UpdateAsync(int clienteId, ClienteUpdateRequest request)
    {
        await _updateValidator.ValidateAndThrowAsync(request);

        var cliente = await _repository.GetByIdAsync(clienteId)
            ?? throw new KeyNotFoundException($"Cliente con ID {clienteId} no encontrado");

        cliente.Nombre = request.Nombre;
        cliente.Genero = request.Genero;
        cliente.Edad = request.Edad;
        cliente.Identificacion = request.Identificacion;
        cliente.Direccion = request.Direccion;
        cliente.Telefono = request.Telefono;
        cliente.Contrasena = request.Contrasena;
        cliente.Estado = request.Estado;

        cliente.Validate();
        await _repository.UpdateAsync(cliente);

        var payload = cliente.ToEventPayload("ClienteActualizado");
        await _eventPublisher.PublishUpdatedAsync(payload);

        return cliente.ToResponse();
    }

    public async Task<ClienteResponse> PatchEstadoAsync(int clienteId, bool estado)
    {
        var cliente = await _repository.GetByIdAsync(clienteId)
            ?? throw new KeyNotFoundException($"Cliente con ID {clienteId} no encontrado");

        if (estado)
            cliente.Enable();
        else
            cliente.Disable();

        await _repository.UpdateAsync(cliente);

        var payload = cliente.ToEventPayload("ClienteEstadoCambiado");
        await _eventPublisher.PublishUpdatedAsync(payload);

        return cliente.ToResponse();
    }

    public async Task<ClienteResponse> DeleteAsync(int clienteId)
    {
        var cliente = await _repository.GetByIdAsync(clienteId)
            ?? throw new KeyNotFoundException($"Cliente con ID {clienteId} no encontrado");

        cliente.Disable();
        await _repository.UpdateAsync(cliente);

        var payload = cliente.ToEventPayload("ClienteEliminado");
        await _eventPublisher.PublishDeletedAsync(payload);

        return cliente.ToResponse();
    }
}
