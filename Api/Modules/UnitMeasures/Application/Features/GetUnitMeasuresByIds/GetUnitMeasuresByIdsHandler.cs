using Api.Modules.UnitMeasures.Application.Contracts;
using Api.Modules.UnitMeasures.Application.Dtos;
using Api.Modules.UnitMeasures.Application.Mappers;
using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.GetUnitMeasuresByIds;

public class GetUnitMeasuresByIdsHandler(IUnitMeasureRepository repository)
    : IRequestHandler<GetUnitMeasuresByIdsQuery, UnitMeasureResponse[]>
{
    public async Task<UnitMeasureResponse[]> Handle(
        GetUnitMeasuresByIdsQuery query,
        CancellationToken ct
    )
    {
        if (query.Ids.Length == 0) return [];

        var unitMeasures = await repository.GetByIdsAsync(query.Ids, ct);

        return unitMeasures
            .Select(u => u.ToResponse())
            .ToArray();
    }
}
