using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Recyclers.Domain;
using Api.Modules.Shared.Infrastructure.Persistence;
using Api.Modules.Shared.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Api.Modules.Recyclers.Infrastructure.Repositories;

public class RecyclerRepository(AppDbContext context) 
: Repository<Recycler>(context), IRecyclerRepository
{
    public async Task<bool> ExistsByNameAsync(
        string name, 
        Guid? excludeId, 
        CancellationToken ct
    )
        => await _context.Recyclers.AnyAsync(
            x => x.Name.ToUpper() == name.Trim().ToUpper() 
            && x.Id != excludeId, 
            ct
        );

    public async Task<bool> CiExistsAsync(
        string ci, 
        Guid? excludeId, 
        CancellationToken ct
    ) 
        => await _context.Recyclers.AnyAsync(
            x => x.Ci == ci && x.Id != excludeId, 
            ct
        );


    public async Task<(List<Recycler> Data, int Total)> GetFilteredAsync(
        Guid? id, 
        int page, 
        int size, 
        CancellationToken ct
    )
    {
        IQueryable<Recycler> query = Query()
            .AsNoTracking()
            .OrderBy(p => p.CreatedAt);

        if(id.HasValue)
            query = query.Where(p => p.Id == id.Value);

        var total = await query.CountAsync(ct);

        var data = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        return (data, total);
    }
}
