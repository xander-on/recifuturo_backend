using Api.Modules.UnitMeasures.Application.Dtos;
using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.GetUnitMeasures;

public record GetUnitMeasuresQuery() : IRequest<List<UnitMeasureResponse>>;
