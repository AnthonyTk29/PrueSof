using ClientesService.Domain.Exceptions;

namespace ClientesService.Domain.Entities;

public class Cliente : Persona
{
    public int ClienteId { get; set; }
    public string Contrasena { get; set; } = null!;
    public bool Estado { get; set; }

    public Cliente() { }

    public Cliente(string nombre, string genero, int edad, string identificacion, string direccion, string telefono, string contrasena, bool estado)
    {
        Nombre = nombre;
        Genero = genero;
        Edad = edad;
        Identificacion = identificacion;
        Direccion = direccion;
        Telefono = telefono;
        Contrasena = contrasena;
        Estado = estado;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Nombre))
            throw new DomainException("El nombre no puede estar vacío");
        if (string.IsNullOrWhiteSpace(Identificacion))
            throw new DomainException("La identificación no puede estar vacía");
        if (string.IsNullOrWhiteSpace(Direccion))
            throw new DomainException("La dirección no puede estar vacía");
        if (string.IsNullOrWhiteSpace(Telefono))
            throw new DomainException("El teléfono no puede estar vacío");
        if (Edad < 0)
            throw new DomainException("La edad no puede ser negativa");
        if (string.IsNullOrWhiteSpace(Contrasena))
            throw new DomainException("La contraseña no puede estar vacía");
    }

    public void Disable() => Estado = false;

    public void Enable() => Estado = true;
}
