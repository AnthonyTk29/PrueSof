using CuentasService.Domain.Common;
using CuentasService.Domain.Exceptions;

namespace CuentasService.Domain.Entities;

public class Movimiento : AuditableEntity
{
    public int Id { get; private set; }
    public int CuentaId { get; private set; }
    public string NumeroCuenta { get; private set; } = null!;
    public DateTime Fecha { get; private set; }
    public string TipoMovimiento { get; private set; } = null!;
    public decimal Valor { get; private set; }
    public decimal Saldo { get; private set; }

    private Movimiento() { }

    public Movimiento(int cuentaId, string numeroCuenta, string tipoMovimiento, decimal valor, decimal saldo)
    {
        if (string.IsNullOrWhiteSpace(numeroCuenta))
            throw new DomainException("El número de cuenta no puede estar vacío");

        if (tipoMovimiento != "DEPOSITO" && tipoMovimiento != "RETIRO")
            throw new DomainException("El tipo de movimiento debe ser DEPOSITO o RETIRO");

        if (valor <= 0)
            throw new DomainException("El valor del movimiento debe ser mayor a cero");

        CuentaId = cuentaId;
        NumeroCuenta = numeroCuenta;
        Fecha = DateTime.UtcNow;
        TipoMovimiento = tipoMovimiento;
        Valor = valor;
        Saldo = saldo;
    }

    public static Movimiento CrearDeposito(int cuentaId, string numeroCuenta, decimal valor, decimal saldo)
    {
        return new Movimiento(cuentaId, numeroCuenta, "DEPOSITO", valor, saldo);
    }

    public static Movimiento CrearRetiro(int cuentaId, string numeroCuenta, decimal valor, decimal saldo)
    {
        return new Movimiento(cuentaId, numeroCuenta, "RETIRO", valor, saldo);
    }
}
