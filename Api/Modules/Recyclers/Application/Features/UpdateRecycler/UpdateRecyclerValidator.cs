using FluentValidation;

namespace Api.Modules.Recyclers.Application.Features.UpdateRecycler;

public class UpdateRecyclerValidator : AbstractValidator<UpdateRecyclerCommand>
{
    public UpdateRecyclerValidator()
    {
        RuleFor(x => x.Recycler.Name)
            .MaximumLength(150).WithMessage("El nombre debe tener máximo 150 caracteres")
            .When(x => x.Recycler.Name is not null);

        RuleFor(x => x.Recycler.Alias)
            .MaximumLength(100).WithMessage("El alias debe tener máximo 100 caracteres")
            .When(x => x.Recycler.Alias is not null);

        RuleFor(x => x.Recycler.Category)
            .IsInEnum().WithMessage("La categoría no es válida")
            .When(x => x.Recycler.Category is not null);
    }
}
