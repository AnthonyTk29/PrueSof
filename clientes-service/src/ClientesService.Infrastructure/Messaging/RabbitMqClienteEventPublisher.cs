using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using ClientesService.Application.DTOs;
using ClientesService.Application.Interfaces;

namespace ClientesService.Infrastructure.Messaging;

public class RabbitMqClienteEventPublisher : IClienteEventPublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private const string ExchangeName = "clientes.exchange";

    public RabbitMqClienteEventPublisher(IConfiguration configuration)
    {
        var factory = new ConnectionFactory
        {
            HostName = configuration.GetValue<string>("RabbitMQ:HostName") ?? "localhost",
            Port = configuration.GetValue<int>("RabbitMQ:Port", 5672),
            UserName = configuration.GetValue<string>("RabbitMQ:UserName") ?? "guest",
            Password = configuration.GetValue<string>("RabbitMQ:Password") ?? "guest"
        };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(ExchangeName, ExchangeType.Direct, durable: true);
    }

    public Task PublishCreatedAsync(ClienteEventPayload payload)
        => PublishAsync("cliente.creado", payload);

    public Task PublishUpdatedAsync(ClienteEventPayload payload)
        => PublishAsync("cliente.actualizado", payload);

    public Task PublishDeletedAsync(ClienteEventPayload payload)
        => PublishAsync("cliente.eliminado", payload);

    private Task PublishAsync(string routingKey, ClienteEventPayload payload)
    {
        var json = JsonSerializer.Serialize(payload);
        var body = Encoding.UTF8.GetBytes(json);
        _channel.BasicPublish(ExchangeName, routingKey, false, null, body);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}
