namespace CuentasService.Domain.Exceptions;

public class SaldoNoDisponibleException : DomainException
{
    public SaldoNoDisponibleException() : base("Saldo no disponible") { }
}
