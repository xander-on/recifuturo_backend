using Api.Modules.UnitMeasures.Application.Dtos;
using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.GetUnitMeasuresByIds;

public record GetUnitMeasuresByIdsQuery(Guid[] Ids)
    : IRequest<UnitMeasureResponse[]>;
