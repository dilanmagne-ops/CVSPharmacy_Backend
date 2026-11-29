using CVSPharmacy_Backend.Core.QueryFilters;
using FluentValidation;

namespace CVSPharmacy_Backend.Services.Validators.Producto;

public class LoteFefoQueryFiltersValidator : AbstractValidator<LoteFefoQueryFilters>
{
    public LoteFefoQueryFiltersValidator()
    {
        RuleFor(f => f.Cantidad).GreaterThan(0)
            .WithMessage("La cantidad solicitada debe ser mayor que cero.");
    }
}
