namespace CuentasService.Application.DTOs;

public record ReporteResponse(
    int ClienteId,
    string Cliente,
    DateTime FechaInicio,
    DateTime FechaFin,
    List<CuentaReporteDto> Cuentas
);

public record CuentaReporteDto(
    string NumeroCuenta,
    string TipoCuenta,
    decimal SaldoInicial,
    bool Estado,
    decimal SaldoDisponible,
    List<MovimientoReporteDto> Movimientos
);

public record MovimientoReporteDto(
    DateTime Fecha,
    string TipoMovimiento,
    decimal Valor,
    decimal Saldo
);
