using CVSPharmacy_Backend.Core.Dtos.Salida;
using FluentValidation;

namespace CVSPharmacy_Backend.Services.Validators.Salida;

public class RegistrarSalidaValidator : AbstractValidator<RegistrarSalidaDto>
{
    public RegistrarSalidaValidator()
    {
        RuleFor(s => s.Motivo).Must(m => m is "Venta" or "Consumo interno" or "Merma")
            .WithMessage("Seleccione Venta, Consumo interno o Merma.");
        RuleFor(s => s.Observaciones).MaximumLength(255);
        RuleFor(s => s.Productos).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Incluya al menos un producto.")
            .Must(items => items.All(p => p != null)).WithMessage("Hay un producto vacío.")
            .Must(items => items.DistinctBy(p => p.ProductoId).Count() == items.Count)
            .WithMessage("Cada producto debe aparecer una sola vez.");
        RuleForEach(s => s.Productos).ChildRules(p =>
        {
            p.RuleFor(i => i.ProductoId).GreaterThan(0);
            p.RuleFor(i => i.Cantidad).GreaterThan(0);
        });
    }
}
