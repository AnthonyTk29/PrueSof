namespace CuentasService.Infrastructure.Messaging;

using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;
using CuentasService.Application.DTOs;
using CuentasService.Application.Interfaces;
using CuentasService.Application.Mappers;
using CuentasService.Domain.Interfaces;

public class RabbitMqClienteEventConsumer : IClienteEventConsumer
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMqClienteEventConsumer> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    private const string ExchangeName = "clientes.exchange";
    private const string QueueName = "cuentas.clientes.queue";
    private const string RoutingKeyCreated = "cliente.creado";
    private const string RoutingKeyUpdated = "cliente.actualizado";
    private const string RoutingKeyDeleted = "cliente.eliminado";

    public RabbitMqClienteEventConsumer(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<RabbitMqClienteEventConsumer> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task StartConsumingAsync(CancellationToken cancellationToken)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMQ:HostName"] ?? "localhost",
                Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = _configuration["RabbitMQ:UserName"] ?? "guest",
                Password = _configuration["RabbitMQ:Password"] ?? "guest"
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(exchange: ExchangeName, type: ExchangeType.Direct, durable: true);
            _channel.QueueDeclare(queue: QueueName, durable: true, exclusive: false, autoDelete: false);

            _channel.QueueBind(queue: QueueName, exchange: ExchangeName, routingKey: RoutingKeyCreated);
            _channel.QueueBind(queue: QueueName, exchange: ExchangeName, routingKey: RoutingKeyUpdated);
            _channel.QueueBind(queue: QueueName, exchange: ExchangeName, routingKey: RoutingKeyDeleted);

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var payload = JsonSerializer.Deserialize<ClienteEventPayload>(message);

                    if (payload == null)
                    {
                        _logger.LogWarning("Received null payload from RabbitMQ");
                        return;
                    }

                    using var scope = _scopeFactory.CreateScope();
                    var repo = scope.ServiceProvider.GetRequiredService<IClienteReadModelRepository>();

                    switch (ea.RoutingKey)
                    {
                        case RoutingKeyCreated:
                            await HandleClienteCreado(payload, repo);
                            break;
                        case RoutingKeyUpdated:
                            await HandleClienteActualizado(payload, repo);
                            break;
                        case RoutingKeyDeleted:
                            await HandleClienteEliminado(payload, repo);
                            break;
                    }

                    _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing RabbitMQ message");
                }
            };

            _channel.BasicConsume(queue: QueueName, autoAck: false, consumer: consumer);
            _logger.LogInformation("RabbitMQ consumer started for queue {QueueName}", QueueName);

            await Task.CompletedTask;
        }
        catch (BrokerUnreachableException ex)
        {
            _logger.LogError(ex, "RabbitMQ broker unreachable");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting RabbitMQ consumer");
        }
    }

    private async Task HandleClienteCreado(ClienteEventPayload payload, IClienteReadModelRepository repo)
    {
        var existing = await repo.GetByClienteIdAsync(payload.Data.ClienteId);
        if (existing != null)
        {
            _logger.LogInformation("Cliente {ClienteId} already exists, skipping creation", payload.Data.ClienteId);
            return;
        }

        var model = payload.Data.ToReadModel();
        await repo.AddOrUpdateAsync(model);
        _logger.LogInformation("Cliente {ClienteId} created in read model", payload.Data.ClienteId);
    }

    private async Task HandleClienteActualizado(ClienteEventPayload payload, IClienteReadModelRepository repo)
    {
        var existing = await repo.GetByClienteIdAsync(payload.Data.ClienteId);
        if (existing == null)
        {
            _logger.LogWarning("Cliente {ClienteId} not found for update, creating", payload.Data.ClienteId);
            var model = payload.Data.ToReadModel();
            await repo.AddOrUpdateAsync(model);
            return;
        }

        payload.Data.ApplyTo(existing);
        await repo.AddOrUpdateAsync(existing);
        _logger.LogInformation("Cliente {ClienteId} updated in read model", payload.Data.ClienteId);
    }

    private async Task HandleClienteEliminado(ClienteEventPayload payload, IClienteReadModelRepository repo)
    {
        var existing = await repo.GetByClienteIdAsync(payload.Data.ClienteId);
        if (existing == null)
        {
            _logger.LogWarning("Cliente {ClienteId} not found for deletion", payload.Data.ClienteId);
            return;
        }

        existing.Estado = false;
        await repo.AddOrUpdateAsync(existing);
        _logger.LogInformation("Cliente {ClienteId} deactivated in read model", payload.Data.ClienteId);
    }
}
