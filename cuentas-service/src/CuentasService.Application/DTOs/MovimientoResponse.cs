namespace CuentasService.Application.DTOs;

public record MovimientoResponse(
    int Id,
    string NumeroCuenta,
    string TipoMovimiento,
    decimal Valor,
    decimal Saldo
);
