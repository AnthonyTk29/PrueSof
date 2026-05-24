using ClientesService.Application.DTOs;

namespace ClientesService.Application.Interfaces;

public interface IClienteEventPublisher
{
    Task PublishCreatedAsync(ClienteEventPayload payload);
    Task PublishUpdatedAsync(ClienteEventPayload payload);
    Task PublishDeletedAsync(ClienteEventPayload payload);
}
