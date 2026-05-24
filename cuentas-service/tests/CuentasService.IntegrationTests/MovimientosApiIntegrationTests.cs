using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CuentasService.Infrastructure.Persistence;
using CuentasService.Domain.Entities;
using CuentasService.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace CuentasService.IntegrationTests;

public class MovimientosApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MovimientosApiIntegrationTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                var consumerDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(IClienteEventConsumer));
                if (consumerDescriptor != null)
                    services.Remove(consumerDescriptor);

                services.AddSingleton<IClienteEventConsumer>(_ => new NoOpClienteEventConsumer());
            });
        });
    }

    [Fact]
    public async Task PostMovimiento_RetiroSinSaldo_Retorna409()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CuentasDbContext>();
            db.ClientesReadModel.Add(new ClienteReadModel
            {
                ClienteId = 1,
                Nombre = "Test",
                Identificacion = "123",
                Estado = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            db.SaveChanges();
        }

        var client = _factory.CreateClient();
        var cuentaRequest = new { numeroCuenta = "99999", tipoCuenta = "AHORRO", saldoInicial = 100, estado = true, clienteId = 1 };
        var cuentaResponse = await client.PostAsJsonAsync("/api/cuentas", cuentaRequest);
        Assert.Equal(HttpStatusCode.Created, cuentaResponse.StatusCode);

        var retiroRequest = new { numeroCuenta = "99999", tipoMovimiento = "RETIRO", valor = -200 };
        var json = JsonSerializer.Serialize(retiroRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/movimientos", content);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Saldo no disponible", body);
    }

    private class NoOpClienteEventConsumer : IClienteEventConsumer
    {
        public Task StartConsumingAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
