using CuentasService.Domain.Common;
using CuentasService.Domain.Exceptions;

namespace CuentasService.Domain.Entities;

public class Cuenta : AuditableEntity
{
    public int Id { get; private set; }
    public string NumeroCuenta { get; private set; } = null!;
    public string TipoCuenta { get; private set; } = null!;
    public decimal SaldoInicial { get; private set; }
    public decimal SaldoDisponible { get; private set; }
    public bool Estado { get; private set; }
    public int ClienteId { get; private set; }

    private Cuenta() { }

    public Cuenta(string numeroCuenta, string tipoCuenta, decimal saldoInicial, bool estado, int clienteId)
    {
        SetNumeroCuenta(numeroCuenta);
        SetTipoCuenta(tipoCuenta);

        if (saldoInicial < 0)
            throw new DomainException("El saldo inicial no puede ser negativo");

        TipoCuenta = tipoCuenta;
        SaldoInicial = saldoInicial;
        SaldoDisponible = saldoInicial;
        Estado = estado;
        ClienteId = clienteId;
    }

    public void SetNumeroCuenta(string numeroCuenta)
    {
        if (string.IsNullOrWhiteSpace(numeroCuenta))
            throw new DomainException("El número de cuenta no puede estar vacío");
        NumeroCuenta = numeroCuenta;
    }

    public void SetTipoCuenta(string tipoCuenta)
    {
        var normalized = tipoCuenta?.ToUpperInvariant();
        if (normalized != "AHORRO" && normalized != "CORRIENTE")
            throw new DomainException("El tipo de cuenta debe ser AHORRO o CORRIENTE");
        TipoCuenta = normalized!;
    }

    public void ActualizarSaldo(decimal nuevoSaldo)
    {
        SaldoDisponible = nuevoSaldo;
    }

    public void Activar()
    {
        Estado = true;
    }

    public void Desactivar()
    {
        Estado = false;
    }
}
