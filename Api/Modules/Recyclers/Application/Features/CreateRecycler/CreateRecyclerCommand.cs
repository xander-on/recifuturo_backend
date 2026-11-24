using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Shared.Domain;
using FluentValidation;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.CreateRecycler;

public record CreateRecyclerRequest(
    string? Ci,
    string Name,
    string? Alias,
    Gender Gender
);


public record CreateRecyclerCommand(CreateRecyclerRequest Recycler)
    : IRequest<CreateRecyclerResponse>;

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
    }
}
