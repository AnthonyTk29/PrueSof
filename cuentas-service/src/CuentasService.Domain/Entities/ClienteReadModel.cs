using CuentasService.Domain.Common;

namespace CuentasService.Domain.Entities;

public class ClienteReadModel : AuditableEntity
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string Nombre { get; set; } = null!;
    public string Identificacion { get; set; } = null!;
    public bool Estado { get; set; }
}
