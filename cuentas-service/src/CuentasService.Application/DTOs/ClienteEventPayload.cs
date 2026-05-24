namespace CuentasService.Application.DTOs;

public class ClienteEventPayload
{
    public Guid EventId { get; set; }
    public string EventType { get; set; }
    public DateTime OccurredAt { get; set; }
    public ClienteEventData Data { get; set; }
}

public class ClienteEventData
{
    public int ClienteId { get; set; }
    public string Nombre { get; set; }
    public string Identificacion { get; set; }
    public bool Estado { get; set; }
}
