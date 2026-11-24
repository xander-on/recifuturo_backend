using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.UpdateUnitMeasure;

public record UpdateUnitMeasureRequest(
    string? Name,
    string? Abbreviation,
    bool? IsActive
);

public record UpdateUnitMeasureCommand(Guid Id, UpdateUnitMeasureRequest UnitMeasure)
    : IRequest<Guid>;
