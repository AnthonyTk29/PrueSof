using ClientesService.Domain.Entities;
using ClientesService.Application.DTOs;

namespace ClientesService.Application.Mappers;

public static class ClienteMapper
{
    public static ClienteResponse ToResponse(this Cliente cliente)
        => new ClienteResponse(
            cliente.ClienteId,
            cliente.Nombre,
            cliente.Genero,
            cliente.Edad,
            cliente.Identificacion,
            cliente.Direccion,
            cliente.Telefono,
            cliente.Estado
        );

    public static ClienteEventPayload ToEventPayload(this Cliente cliente, string eventType)
        => new ClienteEventPayload(
            Guid.NewGuid(),
            eventType,
            DateTime.UtcNow,
            new ClienteEventData(
                cliente.ClienteId,
                cliente.Nombre,
                cliente.Identificacion,
                cliente.Estado
            )
        );
}
