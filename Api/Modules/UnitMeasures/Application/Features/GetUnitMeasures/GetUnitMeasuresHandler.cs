using Api.Modules.UnitMeasures.Application.Contracts;
using Api.Modules.UnitMeasures.Application.Dtos;
using Api.Modules.UnitMeasures.Application.Mappers;
using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.GetUnitMeasures;

public class GetUnitMeasuresHandler(IUnitMeasureRepository repository)
    : IRequestHandler<GetUnitMeasuresQuery, UnitMeasureResponse[]>
{
    public async Task<UnitMeasureResponse[]> Handle(
        GetUnitMeasuresQuery query,
        CancellationToken ct
    )
    {
        var unitMeasures = await repository.GetAllAsync(ct);

        return unitMeasures
            .Select(u => u.ToResponse())
            .ToArray();
    }
}
