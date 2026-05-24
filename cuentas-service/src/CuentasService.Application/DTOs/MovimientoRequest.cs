namespace CuentasService.Application.DTOs;

public class MovimientoCreateRequest
{
    public string NumeroCuenta { get; set; }
    public string TipoMovimiento { get; set; }
    public decimal Valor { get; set; }
}

public class MovimientoUpdateRequest
{
    public string NumeroCuenta { get; set; }
    public string TipoMovimiento { get; set; }
    public decimal Valor { get; set; }
}
