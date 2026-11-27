using FluentValidation;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Product.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(150).WithMessage("El nombre debe tener máximo 150 caracteres");

        RuleFor(x => x.Product.Price)
            .NotNull().WithMessage("El precio es requerido");

        When(x => x.Product.Price is not null, () =>
        {
            RuleFor(x => x.Product.Price!.UnitMeasureId)
                .NotEmpty().WithMessage("La unidad de medida es requerida");

            RuleFor(x => x.Product.Price!)
                .Must(p =>
                    p.ValueA.HasValue ||
                    p.ValueB.HasValue ||
                    p.ValueC.HasValue ||
                    p.ValueD.HasValue
                )
                .WithMessage("Debe enviar al menos un valor");
        });
    }
}
