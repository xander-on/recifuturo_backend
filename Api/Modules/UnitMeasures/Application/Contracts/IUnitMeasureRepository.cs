using Api.Modules.Shared.Application.Contracts;
using Api.Modules.UnitMeasures.Domain;

namespace Api.Modules.UnitMeasures.Application.Contracts;

public interface IUnitMeasureRepository : IRepository<UnitMeasure>
{
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId, CancellationToken ct);

    Task<bool> IsUsedAsync(Guid id, CancellationToken ct);

    Task<UnitMeasure[]> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct
    );
}
