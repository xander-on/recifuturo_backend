using FluentValidation;

namespace Api.Modules.Products.Application.Features.UpdateProduct;

public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Product.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(150).WithMessage("El nombre debe tener máximo 150 caracteres")
            .When(x => x.Product.Name is not null);
    }
}
