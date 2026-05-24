namespace CuentasService.Application.DTOs;

public record CuentaResponse(
    int Id,
    string NumeroCuenta,
    string TipoCuenta,
    decimal SaldoInicial,
    decimal SaldoDisponible,
    bool Estado,
    int ClienteId
);
