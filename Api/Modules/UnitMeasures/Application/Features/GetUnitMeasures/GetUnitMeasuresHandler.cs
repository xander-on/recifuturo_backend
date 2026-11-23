using Api.Modules.UnitMeasures.Application.Contracts;
using Api.Modules.UnitMeasures.Application.Dtos;
using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.GetUnitMeasures;

public class GetUnitMeasuresHandler(IUnitMeasureRepository repository)
    : IRequestHandler<GetUnitMeasuresQuery, List<UnitMeasureResponse>>
{
    public async Task<List<UnitMeasureResponse>> Handle(
        GetUnitMeasuresQuery query,
        CancellationToken ct
    ) => await repository.GetAllAsync(ct);
}
