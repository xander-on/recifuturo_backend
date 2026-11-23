using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Shared.Domain;
using FluentValidation;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.CreateRecycler;

public record CreateRecyclerRequest(
    string? Ci,
    string Name,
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
    }
}
