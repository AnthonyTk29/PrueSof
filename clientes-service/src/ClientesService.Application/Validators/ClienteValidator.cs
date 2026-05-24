using ClientesService.Application.DTOs;
using FluentValidation;

namespace ClientesService.Application.Validators;

public class ClienteCreateValidator : AbstractValidator<ClienteCreateRequest>
{
    public ClienteCreateValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es obligatorio");
        RuleFor(x => x.Identificacion).NotEmpty().WithMessage("La identificación es obligatoria");
        RuleFor(x => x.Direccion).NotEmpty().WithMessage("La dirección es obligatoria");
        RuleFor(x => x.Telefono).NotEmpty().WithMessage("El teléfono es obligatorio");
        RuleFor(x => x.Edad).GreaterThanOrEqualTo(0).WithMessage("La edad debe ser mayor o igual a 0");
        RuleFor(x => x.Contrasena).NotEmpty().WithMessage("La contraseña es obligatoria");
    }
}

public class ClienteUpdateValidator : AbstractValidator<ClienteUpdateRequest>
{
    public ClienteUpdateValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre es obligatorio");
        RuleFor(x => x.Identificacion).NotEmpty().WithMessage("La identificación es obligatoria");
        RuleFor(x => x.Direccion).NotEmpty().WithMessage("La dirección es obligatoria");
        RuleFor(x => x.Telefono).NotEmpty().WithMessage("El teléfono es obligatorio");
        RuleFor(x => x.Edad).GreaterThanOrEqualTo(0).WithMessage("La edad debe ser mayor o igual a 0");
        RuleFor(x => x.Contrasena).NotEmpty().WithMessage("La contraseña es obligatoria");
    }
}
