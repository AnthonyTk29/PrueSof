using Microsoft.AspNetCore.Mvc;
using Moq;
using CuentasService.Api.Controllers;
using CuentasService.Application.DTOs;
using CuentasService.Application.Interfaces;
using CuentasService.Domain.Exceptions;

namespace CuentasService.UnitTests;

public class MovimientosControllerTests
{
    [Fact]
    public async Task PostMovimiento_ConSaldoSuficiente_Retorna201()
    {
        var mockService = new Mock<IMovimientoService>();
        mockService.Setup(s => s.CreateAsync(It.IsAny<MovimientoCreateRequest>()))
            .ReturnsAsync(new MovimientoResponse(1, "12345", "DEPOSITO", 500, 1500));

        var controller = new MovimientosController(mockService.Object);
        var request = new MovimientoCreateRequest { NumeroCuenta = "12345", TipoMovimiento = "DEPOSITO", Valor = 500 };

        var result = await controller.Create(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal("GetById", createdResult.ActionName);
    }

    [Fact]
    public async Task PostMovimiento_ConSaldoInsuficiente_Retorna409()
    {
        var mockService = new Mock<IMovimientoService>();
        mockService.Setup(s => s.CreateAsync(It.IsAny<MovimientoCreateRequest>()))
            .ThrowsAsync(new SaldoNoDisponibleException());

        var controller = new MovimientosController(mockService.Object);
        var request = new MovimientoCreateRequest { NumeroCuenta = "12345", TipoMovimiento = "RETIRO", Valor = -200 };

        var ex = await Assert.ThrowsAsync<SaldoNoDisponibleException>(() => controller.Create(request));
        Assert.Equal("Saldo no disponible", ex.Message);
    }
}
