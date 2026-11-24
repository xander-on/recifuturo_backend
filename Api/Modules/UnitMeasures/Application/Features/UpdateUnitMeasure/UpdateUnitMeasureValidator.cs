using FluentValidation;

namespace Api.Modules.UnitMeasures.Application.Features.UpdateUnitMeasure;

public class UpdateUnitMeasureValidator : AbstractValidator<UpdateUnitMeasureCommand>
{
    public UpdateUnitMeasureValidator()
    {
        RuleFor(x => x.UnitMeasure.Name)
            .MinimumLength(2).WithMessage("Mínimo 2 caracteres")
            .MaximumLength(50).WithMessage("Máximo 50 caracteres")
            .When(x => x.UnitMeasure.Name is not null);

        RuleFor(x => x.UnitMeasure.Abbreviation)
            .MaximumLength(10)
            .When(x => x.UnitMeasure.Abbreviation is not null);
    }
}
