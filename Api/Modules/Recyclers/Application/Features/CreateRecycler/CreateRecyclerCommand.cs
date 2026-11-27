using Api.Modules.Recyclers.Domain;
using Api.Modules.Shared.Domain;
using FluentValidation;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.CreateRecycler;

public record CreateRecyclerRequest(
    string? Ci,
    string Name,
    string? Alias,
    Gender Gender,
    RecyclerCategory? Category
);


public record CreateRecyclerCommand(CreateRecyclerRequest Recycler)
    : IRequest<Guid>;

public class CreateRecyclerValidator : AbstractValidator<CreateRecyclerCommand>
{
    public CreateRecyclerValidator()
    {
        RuleFor(x => x.Recycler.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(150).WithMessage("El nombre debe tener máximo 150 caracteres");

        RuleFor(x => x.Recycler.Alias)
            .MaximumLength(100).WithMessage("El alias debe tener máximo 100 caracteres")
            .When(x => x.Recycler.Alias is not null);

        RuleFor(x => x.Recycler.Category)
            .IsInEnum().WithMessage("La categoría no es válida")
            .When(x => x.Recycler.Category is not null);
    }
}
