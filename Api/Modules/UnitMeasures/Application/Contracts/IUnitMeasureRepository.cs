using Api.Modules.UnitMeasures.Application.Dtos;
using Api.Modules.UnitMeasures.Domain;

namespace Api.Modules.UnitMeasures.Application.Contracts;

public interface IUnitMeasureRepository
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct);
    Task<UnitMeasure> AddAsync(UnitMeasure unitMeasure, CancellationToken ct);
    Task<List<UnitMeasureResponse>> GetAllAsync(CancellationToken ct);

    Task<List<UnitMeasure>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct
    );

}
