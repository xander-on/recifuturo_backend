using FluentValidation;

namespace Api.Modules.UnitMeasures.Application.Features.CreateUnitMeasure;

public class CreateUnitMeasureValidator : AbstractValidator<CreateUnitMeasureCommand>
{
    public CreateUnitMeasureValidator()
    {
        RuleFor(x => x.UnitMeasure.Name)
            .NotEmpty().WithMessage("El nombre no puede estar vacío")
            .MinimumLength(2).WithMessage("Mínimo 2 caracteres")
            .MaximumLength(50).WithMessage("Máximo 50 caracteres");

        RuleFor(x => x.UnitMeasure.Abbreviation)
            .MaximumLength(10)
            .When(x => x.UnitMeasure.Abbreviation != null);
    }
}
