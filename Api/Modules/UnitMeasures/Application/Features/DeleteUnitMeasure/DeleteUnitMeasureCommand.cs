using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.DeleteUnitMeasure;

public record DeleteUnitMeasureCommand(Guid Id)
    : IRequest<Guid>;
