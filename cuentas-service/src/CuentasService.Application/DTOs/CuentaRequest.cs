namespace CuentasService.Application.DTOs;

public class CuentaCreateRequest
{
    public string NumeroCuenta { get; set; }
    public string TipoCuenta { get; set; }
    public decimal SaldoInicial { get; set; }
    public bool Estado { get; set; }
    public int ClienteId { get; set; }
}

public class CuentaUpdateRequest
{
    public string NumeroCuenta { get; set; }
    public string TipoCuenta { get; set; }
    public decimal SaldoInicial { get; set; }
    public bool Estado { get; set; }
    public int ClienteId { get; set; }
}
