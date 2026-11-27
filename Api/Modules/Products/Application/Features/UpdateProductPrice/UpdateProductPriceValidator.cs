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
                    p.Low.HasValue ||
                    p.Normal.HasValue ||
                    p.High.HasValue
                )
                .WithMessage("Debe enviar al menos un campo a actualizar.");

            RuleFor(x => x.Price!.UnitMeasureId)
                .Must(id => id is null || id != Guid.Empty)
                .WithMessage("La unidad de medida no puede estar vacía.");

            RuleFor(x => x.Price!.Low)
                .Must(value => value is null or >= 0)
                .WithMessage("Low no puede ser negativo.");

            RuleFor(x => x.Price!.Normal)
                .Must(value => value is null or >= 0)
                .WithMessage("Normal no puede ser negativo.");

            RuleFor(x => x.Price!.High)
                .Must(value => value is null or >= 0)
                .WithMessage("High no puede ser negativo.");
        });
    }
}
