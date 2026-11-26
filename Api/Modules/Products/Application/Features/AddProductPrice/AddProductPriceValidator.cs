using FluentValidation;

namespace Api.Modules.Products.Application.Features.AddProductPrice;

public class AddProductPriceValidator : AbstractValidator<AddProductPriceCommand>
{
    public AddProductPriceValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("El producto es requerido.");

        RuleFor(x => x.Price.UnitMeasureId)
            .NotEmpty().WithMessage("La unidad de medida es requerida.");

        RuleFor(x => x.Price)
            .Must(p =>
                p.ValueA.HasValue ||
                p.ValueB.HasValue ||
                p.ValueC.HasValue ||
                p.ValueD.HasValue
            )
            .WithMessage("Debe enviar al menos un valor.");

        RuleFor(x => x.Price.ValueA)
            .Must(v => v is null or >= 0)
            .WithMessage("ValueA no puede ser negativo.");

        RuleFor(x => x.Price.ValueB)
            .Must(v => v is null or >= 0)
            .WithMessage("ValueB no puede ser negativo.");

        RuleFor(x => x.Price.ValueC)
            .Must(v => v is null or >= 0)
            .WithMessage("ValueC no puede ser negativo.");

        RuleFor(x => x.Price.ValueD)
            .Must(v => v is null or >= 0)
            .WithMessage("ValueD no puede ser negativo.");
    }
}
