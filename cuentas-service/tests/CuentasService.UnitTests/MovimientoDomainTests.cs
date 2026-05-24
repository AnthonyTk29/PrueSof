using Moq;
using CuentasService.Domain.Entities;
using CuentasService.Domain.Interfaces;
using CuentasService.Application.DTOs;
using CuentasService.Application.Interfaces;
using CuentasService.Application.Services;

namespace CuentasService.UnitTests;

public class MovimientoDomainTests
{
    [Fact]
    public void DebeCrearDeposito()
    {
        var movimiento = Movimiento.CrearDeposito(1, "47890", 500, 1500);

        Assert.Equal("DEPOSITO", movimiento.TipoMovimiento);
        Assert.Equal(500, movimiento.Valor);
        Assert.Equal(1500, movimiento.Saldo);
        Assert.Equal(1, movimiento.CuentaId);
        Assert.Equal("47890", movimiento.NumeroCuenta);
    }

    [Fact]
    public async Task DebeCalcularSaldoCorrectamente()
    {
        var cuentaRepoMock = new Mock<ICuentaRepository>();
        var movRepoMock = new Mock<IMovimientoRepository>();
        var cuenta = new Cuenta("12345", "AHORRO", 1000, true, 1);
        cuentaRepoMock.Setup(r => r.GetByNumeroCuentaAsync("12345")).ReturnsAsync(cuenta);

        var service = new MovimientoService(movRepoMock.Object, cuentaRepoMock.Object);
        var request = new MovimientoCreateRequest { NumeroCuenta = "12345", TipoMovimiento = "DEPOSITO", Valor = 500 };

        var response = await service.CreateAsync(request);

        Assert.Equal(1500, response.Saldo);
        Assert.Equal("DEPOSITO", response.TipoMovimiento);
    }
}
