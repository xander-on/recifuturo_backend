using Api.Modules.UnitMeasures.Application.Contracts;
using Api.Modules.UnitMeasures.Application.Dtos;
using Api.Modules.UnitMeasures.Application.Mappers;

namespace Api.Modules.UnitMeasures.Infrastructure.Readers;

public class UnitMeasureReader(IUnitMeasureRepository repository)
    : IUnitMeasureReader
{
    public async Task<UnitMeasureResponse[]> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct
    )
    {
        if (ids.Count == 0) return [];

        var unitMeasures = await repository.GetByIdsAsync(ids, ct);
        return unitMeasures
            .Select(u => u.ToResponse())
            .ToArray();
    }
}