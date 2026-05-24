namespace CuentasService.Application.Interfaces;

public interface IClienteEventConsumer
{
    Task StartConsumingAsync(CancellationToken cancellationToken);
}
