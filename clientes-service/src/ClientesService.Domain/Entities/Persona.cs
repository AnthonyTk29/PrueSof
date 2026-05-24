using ClientesService.Domain.Common;

namespace ClientesService.Domain.Entities;

public class Persona : AuditableEntity
{
    public int Id { get; protected set; }
    public string Nombre { get; set; } = null!;
    public string Genero { get; set; } = null!;
    public int Edad { get; set; }
    public string Identificacion { get; set; } = null!;
    public string Direccion { get; set; } = null!;
    public string Telefono { get; set; } = null!;
}
