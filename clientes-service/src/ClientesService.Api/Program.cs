using ClientesService.Api.Filters;
using ClientesService.Api.Middleware;
using ClientesService.Application.Interfaces;
using ClientesService.Application.Mappers;
using ClientesService.Application.Services;
using ClientesService.Application.Validators;
using ClientesService.Infrastructure;
using ClientesService.Infrastructure.Persistence;
using ClientesService.Infrastructure.Persistence.Seeders;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options => options.Filters.Add<ApiResponseFilter>());
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressMapClientErrors = true;
    options.InvalidModelStateResponseFactory = ctx =>
    {
        var errors = ctx.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage);
        return new BadRequestObjectResult(new
        {
            status = 400,
            error = "Validation error",
            message = string.Join("; ", errors)
        });
    };
});
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<ClienteCreateValidator>();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IClienteService, ClienteService>();
Action<DbContextOptionsBuilder>? configureDb = null;
if (builder.Environment.IsEnvironment("Testing"))
    configureDb = opts => opts.UseInMemoryDatabase("ClientesTestDb");
builder.Services.AddInfrastructure(builder.Configuration, configureDb);

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandler>();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClientesDbContext>();
    db.Database.EnsureCreated();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClientesDbContext>();
    await ClientesDbContextSeeder.SeedAsync(db);
}

app.Run();

public partial class Program { }
