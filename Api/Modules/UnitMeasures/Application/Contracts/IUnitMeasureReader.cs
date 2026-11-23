using Api.Modules.UnitMeasures.Application.Dtos;

namespace Api.Modules.UnitMeasures.Application.Contracts;

public interface IUnitMeasureReader
{
    Task<UnitMeasureResponse[]> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct
    );
}