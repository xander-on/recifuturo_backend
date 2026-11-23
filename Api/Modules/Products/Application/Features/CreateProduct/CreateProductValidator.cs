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
            .NotEmpty().WithMessage("Debe tener al menos un precio");

        RuleFor(x => x.Product.Prices)
            .Must(prices => prices.Any(p =>
                p.ValueA.HasValue ||
                p.ValueB.HasValue ||
                p.ValueC.HasValue ||
                p.ValueD.HasValue
            ))
            .WithMessage("Debe enviar al menos un valor");
    }
}
