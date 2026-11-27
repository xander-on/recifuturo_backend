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
                    p.PriceLow.HasValue ||
                    p.PriceNormal.HasValue ||
                    p.PriceHigh.HasValue
                )
                .WithMessage("Debe enviar al menos un campo a actualizar.");

            RuleFor(x => x.Price!.UnitMeasureId)
                .Must(id => id is null || id != Guid.Empty)
                .WithMessage("La unidad de medida no puede estar vacía.");

            RuleFor(x => x.Price!.PriceLow)
                .Must(value => value is null or > 0)
                .WithMessage("priceLow debe ser mayor a 0.");

            RuleFor(x => x.Price!.PriceNormal)
                .Must(value => value is null or > 0)
                .WithMessage("priceNormal debe ser mayor a 0.");

            RuleFor(x => x.Price!.PriceHigh)
                .Must(value => value is null or > 0)
                .WithMessage("priceHigh debe ser mayor a 0.");
        });
    }
}
