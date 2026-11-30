using CVSPharmacy_Backend.Core.QueryFilters;
using FluentValidation;

namespace CVSPharmacy_Backend.Services.Validators.Salida;

public sealed class SalidaQueryFiltersValidator : AbstractValidator<SalidaQueryFilters>
{
    public SalidaQueryFiltersValidator()
    {
        RuleFor(f => f.ProductoId).GreaterThan(0).WithMessage("El ID del producto debe ser positivo.");
        RuleFor(f => f.FechaHasta).Must((f, hasta) =>
                !f.FechaDesde.HasValue || !hasta.HasValue || hasta.Value >= f.FechaDesde.Value)
            .WithMessage("La fecha final debe ser igual o posterior a la fecha inicial.");
    }
}
