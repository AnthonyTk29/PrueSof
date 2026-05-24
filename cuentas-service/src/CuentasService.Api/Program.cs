using CuentasService.Api.Filters;
using CuentasService.Api.Middleware;
using CuentasService.Application.Interfaces;
using CuentasService.Application.Services;
using CuentasService.Infrastructure;
using CuentasService.Infrastructure.Persistence;
using CuentasService.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options => options.Filters.Add<ApiResponseFilter>());
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressMapClientErrors = true;
});
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ICuentaService, CuentaService>();
builder.Services.AddScoped<IMovimientoService, MovimientoService>();
builder.Services.AddScoped<IReporteService, ReporteService>();
Action<DbContextOptionsBuilder>? configureDb = null;
if (builder.Environment.IsEnvironment("Testing"))
    configureDb = opts => opts.UseInMemoryDatabase("CuentasTestDb");
builder.Services.AddInfrastructure(builder.Configuration, configureDb);

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandler>();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CuentasDbContext>();
    db.Database.EnsureCreated();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CuentasDbContext>();
    await CuentasDbContextSeeder.SeedAsync(db);
}

var consumer = app.Services.GetRequiredService<IClienteEventConsumer>();
_ = consumer.StartConsumingAsync(CancellationToken.None);

app.Run();

public partial class Program { }
