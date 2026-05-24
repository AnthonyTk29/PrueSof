namespace CuentasService.Application.Mappers;

using CuentasService.Application.DTOs;
using CuentasService.Domain.Entities;

public static class MappingExtensions
{
    public static CuentaResponse ToResponse(this Cuenta cuenta)
    {
        return new CuentaResponse(
            cuenta.Id,
            cuenta.NumeroCuenta,
            cuenta.TipoCuenta,
            cuenta.SaldoInicial,
            cuenta.SaldoDisponible,
            cuenta.Estado,
            cuenta.ClienteId
        );
    }

    public static MovimientoResponse ToResponse(this Movimiento movimiento)
    {
        return new MovimientoResponse(
            movimiento.Id,
            movimiento.NumeroCuenta,
            movimiento.TipoMovimiento,
            movimiento.Valor,
            movimiento.Saldo
        );
    }

    public static Cuenta ToEntity(this CuentaCreateRequest request)
    {
        return new Cuenta(
            request.NumeroCuenta,
            request.TipoCuenta,
            request.SaldoInicial,
            request.Estado,
            request.ClienteId
        );
    }

    public static Movimiento ToDeposito(this MovimientoCreateRequest request, int cuentaId, decimal saldo)
    {
        return Movimiento.CrearDeposito(cuentaId, request.NumeroCuenta, request.Valor, saldo);
    }

    public static Movimiento ToRetiro(this MovimientoCreateRequest request, int cuentaId, decimal saldo)
    {
        return Movimiento.CrearRetiro(cuentaId, request.NumeroCuenta, Math.Abs(request.Valor), saldo);
    }

    public static ClienteReadModel ToReadModel(this ClienteEventData data)
    {
        return new ClienteReadModel
        {
            ClienteId = data.ClienteId,
            Nombre = data.Nombre,
            Identificacion = data.Identificacion,
            Estado = data.Estado,
        };
    }

    public static void ApplyTo(this ClienteEventData data, ClienteReadModel model)
    {
        model.Nombre = data.Nombre;
        model.Identificacion = data.Identificacion;
        model.Estado = data.Estado;
    }
}
