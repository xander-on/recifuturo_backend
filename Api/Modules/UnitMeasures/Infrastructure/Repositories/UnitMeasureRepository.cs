using Api.Modules.UnitMeasures.Application.Contracts;
using Api.Modules.UnitMeasures.Application.Dtos;
using Api.Modules.UnitMeasures.Domain;
using Api.Modules.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Modules.UnitMeasures.Infrastructure.Repositories;

public class UnitMeasureRepository(AppDbContext context) : IUnitMeasureRepository
{
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct)
        => await context.UnitMeasures.AnyAsync(x => x.Name == name, ct);

    public async Task<UnitMeasure> AddAsync(UnitMeasure unitMeasure, CancellationToken ct)
    {
        await context.UnitMeasures.AddAsync(unitMeasure, ct);
        await context.SaveChangesAsync(ct);
        return unitMeasure;
    }

    public async Task<List<UnitMeasureResponse>> GetAllAsync(CancellationToken ct)
        => await context.UnitMeasures
            .AsNoTracking()
            .Select(u => new UnitMeasureResponse(u.Id, u.Name, u.IsActive, u.Abbreviation))
            .ToListAsync(ct);
            

    public async Task<List<UnitMeasure>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken ct
    )
    {
        if (ids.Count == 0) return [];

        return await context.UnitMeasures
            .AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .ToListAsync(ct);
    }

}
