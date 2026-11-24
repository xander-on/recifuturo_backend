using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Recyclers.Domain;
using Api.Modules.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Modules.Recyclers.Infrastructure.Repositories;

public class RecyclerRepository(AppDbContext context) : IRecyclerRepository
{
    public async Task<bool> NameExistsAsync(string name, Guid? excludeId, CancellationToken ct)
        => await context.Recyclers.AnyAsync(x =>
            x.Name.ToUpper() == name.Trim().ToUpper() && x.Id != excludeId, ct);

    public async Task<bool> CiExistsAsync(string ci, Guid? excludeId, CancellationToken ct)
        => await context.Recyclers.AnyAsync(x => x.Ci == ci && x.Id != excludeId, ct);

    public async Task<Recycler?> GetByIdAsync(Guid id, CancellationToken ct)
        => await context.Recyclers.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<Recycler> AddAsync(Recycler recycler, CancellationToken ct)
    {
        await context.Recyclers.AddAsync(recycler, ct);
        await context.SaveChangesAsync(ct);
        return recycler;
    }

    public async Task<Recycler> UpdateAsync(Recycler recycler, CancellationToken ct)
    {
        context.Recyclers.Update(recycler);
        await context.SaveChangesAsync(ct);
        return recycler;
    }

    public async Task<Recycler> DeleteAsync(Recycler recycler, CancellationToken ct)
    {
        recycler.Delete();
        await context.SaveChangesAsync(ct);
        return recycler;
    }

    public async Task<List<RecyclerResponse>> GetAllAsync(CancellationToken ct)
        => await context.Recyclers
            .AsNoTracking()
            .Select(r => new RecyclerResponse(
                r.Id,
                r.Ci,
                r.Name,
                r.Alias,
                r.Gender
            ))
            .ToListAsync(ct);
}
