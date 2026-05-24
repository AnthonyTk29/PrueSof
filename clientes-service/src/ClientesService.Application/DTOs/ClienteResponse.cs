namespace ClientesService.Application.DTOs;

public record ClienteResponse(
    int ClienteId,
    string Nombre,
    string Genero,
    int Edad,
    string Identificacion,
    string Direccion,
    string Telefono,
    bool Estado
);
