using System.Reflection;
using ClientesService.Domain.Entities;
using ClientesService.Domain.Exceptions;
using ClientesService.Application.Mappers;
using ClientesService.Application.DTOs;

namespace ClientesService.UnitTests;

public class ClienteDomainTests
{
    [Fact]
    public void DebeCrearClienteValido()
    {
        var cliente = new Cliente("Juan Pérez", "Masculino", 30, "1234567890", "Calle 123", "555-1234", "pass123", true);
        cliente.ClienteId = 1;

        cliente.Validate();

        Assert.Equal("Juan Pérez", cliente.Nombre);
        Assert.Equal("Masculino", cliente.Genero);
        Assert.Equal(30, cliente.Edad);
        Assert.Equal("1234567890", cliente.Identificacion);
        Assert.Equal("Calle 123", cliente.Direccion);
        Assert.Equal("555-1234", cliente.Telefono);
        Assert.Equal("pass123", cliente.Contrasena);
        Assert.True(cliente.Estado);
        Assert.Equal(1, cliente.ClienteId);
    }

    [Fact]
    public void NoDebePermitirEdadNegativa()
    {
        var cliente = new Cliente("Juan", "M", -5, "123", "Dir", "Tel", "pass", true);

        var ex = Assert.Throws<DomainException>(() => cliente.Validate());
        Assert.Equal("La edad no puede ser negativa", ex.Message);
    }

    [Fact]
    public void NoDebePermitirNombreVacio()
    {
        var cliente = new Cliente("", "M", 20, "123", "Dir", "Tel", "pass", true);

        var ex = Assert.Throws<DomainException>(() => cliente.Validate());
        Assert.Equal("El nombre no puede estar vacío", ex.Message);
    }

    [Fact]
    public void NoDebeExponerContrasenaEnResponse()
    {
        var cliente = new Cliente("Juan", "M", 30, "123", "Dir", "Tel", "secreta", true);
        cliente.ClienteId = 1;

        var response = cliente.ToResponse();

        Assert.Equal(1, response.ClienteId);
        Assert.Equal("Juan", response.Nombre);
        var prop = typeof(ClienteResponse).GetProperty("Contrasena", BindingFlags.Public | BindingFlags.Instance);
        Assert.Null(prop);
    }
}
