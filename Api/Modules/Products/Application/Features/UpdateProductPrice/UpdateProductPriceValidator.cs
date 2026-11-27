using FluentValidation;

namespace Api.Modules.Products.Application.Features.UpdateProductPrice;

public class UpdateProductPriceValidator : AbstractValidator<UpdateProductPriceCommand>
{
    public UpdateProductPriceValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("El producto es requerido.");

        RuleFor(x => x.Price)
            .NotNull().WithMessage("La petición es requerida.");

        When(x => x.Price is not null, () =>
        {
            RuleFor(x => x.Price!)
                .Must(p =>
                    p.UnitMeasureId.HasValue ||
                    p.ValueA.HasValue ||
                    p.ValueB.HasValue ||
                    p.ValueC.HasValue ||
                    p.ValueD.HasValue
                )
                .WithMessage("Debe enviar al menos un campo a actualizar.");

            RuleFor(x => x.Price!.UnitMeasureId)
                .Must(id => id is null || id != Guid.Empty)
                .WithMessage("La unidad de medida no puede estar vacía.");

            RuleFor(x => x.Price!.ValueA)
                .Must(value => value is null or >= 0)
                .WithMessage("ValueA no puede ser negativo.");

            RuleFor(x => x.Price!.ValueB)
                .Must(value => value is null or >= 0)
                .WithMessage("ValueB no puede ser negativo.");

            RuleFor(x => x.Price!.ValueC)
                .Must(value => value is null or >= 0)
                .WithMessage("ValueC no puede ser negativo.");

            RuleFor(x => x.Price!.ValueD)
                .Must(value => value is null or >= 0)
                .WithMessage("ValueD no puede ser negativo.");
        });
    }
}
