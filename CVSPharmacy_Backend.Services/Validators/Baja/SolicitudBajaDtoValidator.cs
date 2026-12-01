using System;
using System.Collections.Generic;
using System.Text;

using CVSPharmacy_Backend.Core.DTOs.Baja;
using FluentValidation;

namespace CVSPharmacy_Backend.Services.Validators.Baja;

public class SolicitudBajaDtoValidator : AbstractValidator<SolicitudBajaDto>
{
    public SolicitudBajaDtoValidator()
    {
        RuleFor(x => x.LoteId)
            .GreaterThan(0)
            .WithMessage("Selecciona un lote válido.");

        RuleFor(x => x.Cantidad)
            .GreaterThan(0)
            .WithMessage("La cantidad debe ser mayor que cero.");

        RuleFor(x => x.Observacion)
            .MaximumLength(255)
            .WithMessage("La observación admite hasta 255 caracteres.");
    }
}

