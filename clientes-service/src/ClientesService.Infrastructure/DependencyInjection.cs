using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ClientesService.Domain.Interfaces;
using ClientesService.Infrastructure.Persistence;
using ClientesService.Infrastructure.Persistence.Repositories;
using ClientesService.Infrastructure.Messaging;
using ClientesService.Application.Interfaces;

namespace ClientesService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? configureDbContext = null)
    {
        services.AddDbContext<ClientesDbContext>(options =>
        {
            if (configureDbContext != null)
                configureDbContext(options);
            else
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IClienteEventPublisher, RabbitMqClienteEventPublisher>();

        return services;
    }
}
