using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ClientesService.Infrastructure.Persistence;
using ClientesService.Application.DTOs;
using ClientesService.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace ClientesService.IntegrationTests;

public class ClientesApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ClientesApiIntegrationTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                var publisherDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(IClienteEventPublisher));
                if (publisherDescriptor != null)
                    services.Remove(publisherDescriptor);

                services.AddScoped<IClienteEventPublisher>(_ => new NoOpClienteEventPublisher());
            });
        });
    }

    [Fact]
    public async Task PostCliente_CriaCliente_Retorna201()
    {
        var client = _factory.CreateClient();
        var request = new { nombre = "María", genero = "F", edad = 25, identificacion = "987654321", direccion = "Av. Principal", telefono = "555-5678", contrasena = "mypass", estado = true };

        var response = await client.PostAsJsonAsync("/api/clientes", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var wrapper = await response.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.NotNull(wrapper);
        var data = wrapper!.RootElement.GetProperty("data");
        Assert.True(data.GetProperty("clienteId").GetInt32() > 0);
    }

    [Fact]
    public async Task GetClientes_RetornaLista()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/clientes");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private class NoOpClienteEventPublisher : IClienteEventPublisher
    {
        public Task PublishCreatedAsync(ClienteEventPayload payload) => Task.CompletedTask;
        public Task PublishUpdatedAsync(ClienteEventPayload payload) => Task.CompletedTask;
        public Task PublishDeletedAsync(ClienteEventPayload payload) => Task.CompletedTask;
    }
}
