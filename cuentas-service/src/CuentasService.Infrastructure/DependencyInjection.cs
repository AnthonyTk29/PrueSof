using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CuentasService.Domain.Interfaces;
using CuentasService.Infrastructure.Persistence;
using CuentasService.Infrastructure.Persistence.Repositories;
using CuentasService.Infrastructure.Messaging;
using CuentasService.Application.Interfaces;

namespace CuentasService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? configureDbContext = null)
    {
        services.AddDbContext<CuentasDbContext>(options =>
        {
            if (configureDbContext != null)
                configureDbContext(options);
            else
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<ICuentaRepository, CuentaRepository>();
        services.AddScoped<IMovimientoRepository, MovimientoRepository>();
        services.AddScoped<IClienteReadModelRepository, ClienteReadModelRepository>();
        services.AddSingleton<IClienteEventConsumer, RabbitMqClienteEventConsumer>();

        return services;
    }
}
