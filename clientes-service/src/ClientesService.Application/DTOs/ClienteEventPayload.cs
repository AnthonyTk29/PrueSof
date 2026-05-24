namespace ClientesService.Application.DTOs;

public record ClienteEventPayload(
    Guid EventId,
    string EventType,
    DateTime OccurredAt,
    ClienteEventData Data
);

public record ClienteEventData(
    int ClienteId,
    string Nombre,
    string Identificacion,
    bool Estado
);
