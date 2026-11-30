using CVSPharmacy_Backend.Core.DTOs.Usuario;
using FluentValidation;

namespace CVSPharmacy_Backend.Services.Validators.Usuario;

public sealed class EditarUsuarioValidator : AbstractValidator<EditarUsuarioDto>
{
    public EditarUsuarioValidator()
    {
        RuleFor(x => x.NombreCompleto).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Rol).NotEmpty();
    }
}
