using FluentValidation;

namespace Api.Modules.Products.Application.Features.UpdateProduct;

public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(150).WithMessage("El nombre debe tener máximo 150 caracteres")
            .When(x => x.Name is not null);

        When(x => x.Prices is not null, () =>
        {
            RuleFor(x => x.Prices!.UnitMeasureId)
                .Must(id => id is null || id != Guid.Empty)
                .WithMessage("La unidad de medida no puede estar vacia");

            RuleFor(x => x.Prices!.PriceLow)
                .Must(p => p is null or > 0)
                .WithMessage("priceLow debe ser mayor a 0");

            RuleFor(x => x.Prices!.PriceNormal)
                .Must(v => v is null or > 0)
                .WithMessage("priceNormal debe ser mayor a 0.");

            RuleFor(x => x.Prices!.PriceHigh)
                .Must(v => v is null or > 0)
                .WithMessage("priceHigh debe ser mayor a 0.");
        });
    }
}
