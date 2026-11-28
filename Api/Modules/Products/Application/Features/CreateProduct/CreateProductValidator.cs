using FluentValidation;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Product.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(150).WithMessage("El nombre debe tener máximo 150 caracteres");

        RuleFor(x => x.Product.Prices)
            .NotNull().WithMessage("El precio es requerido");

        When(x => x.Product.Prices is not null, () =>
        {
            RuleFor(x => x.Product.Prices!.UnitMeasureId)
                .NotEmpty().WithMessage("La unidad de medida es requerida");

            RuleFor(x => x.Product.Prices.PriceNormal)
                .Must(v => v > 0)
                .WithMessage("El precio normal es requerido y debe ser mayor a 0.");

            RuleFor(x => x.Product.Prices!.PriceLow)
                .Must(v => v is null or > 0)
                .WithMessage("priceLow debe ser mayor a 0.");

            RuleFor(x => x.Product.Prices!.PriceHigh)
                .Must(v => v is null or > 0)
                .WithMessage("priceHigh debe ser mayor a 0.");
        });
    }
}
