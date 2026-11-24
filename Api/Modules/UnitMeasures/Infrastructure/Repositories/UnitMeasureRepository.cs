using Api.Modules.Products.Domain;
using Api.Modules.Shared.Infrastructure.Persistence;
using Api.Modules.Shared.Infrastructure.Repositories;
using Api.Modules.UnitMeasures.Application.Contracts;
using Api.Modules.UnitMeasures.Domain;
using Microsoft.EntityFrameworkCore;

namespace Api.Modules.UnitMeasures.Infrastructure.Repositories;

public class UnitMeasureRepository(AppDbContext context)
    : Repository<UnitMeasure>(context), IUnitMeasureRepository
{
    public async Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludeId,
        CancellationToken ct
    )
        => await Query().AnyAsync(
            x => x.Name == name && (excludeId == null || x.Id != excludeId),
            ct
        );

    public async Task<bool> IsUsedAsync(Guid id, CancellationToken ct)
        => await _context.Set<ProductPrice>()
            .AnyAsync(p => p.UnitMeasureId == id, ct);

    public async Task<UnitMeasure[]> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct
    )
    {
        if (ids.Count == 0) return [];

        return await Query()
            .Where(u => ids.Contains(u.Id))
            .ToArrayAsync(ct);
    }
}
