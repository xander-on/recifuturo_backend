using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.CreateUnitMeasure;

public record CreateUnitMeasureRequest(string Name, string? Abbreviation);

public record CreateUnitMeasureCommand(CreateUnitMeasureRequest UnitMeasure)
    : IRequest<Guid>;
