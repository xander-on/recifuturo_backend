using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Domain;
using Api.Modules.Shared.Infrastructure.Persistence;
using Api.Modules.Shared.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Api.Modules.Products.Infrastructure.Repositories;

public class ProductRepository(AppDbContext context)
    : Repository<Product>(context), IProductRepository
{
    protected override IQueryable<Product> Query()
        => _context.Set<Product>()
            .Include(p => p.Price);

    public async Task<bool> ExistsByNameAsync(
        string name,
        Guid excludeId,
        CancellationToken ct
    )
    {
        var cleanName = name.Trim().ToUpper();
        return await _context.Products.AnyAsync(
            x => x.Name.ToUpper() == cleanName && x.Id != excludeId,
            ct
        );
    }

    public async Task<(List<Product> Data, int Total)> GetFilteredAsync(
        Guid? id,
        int page,
        int size,
        CancellationToken ct
    )
    {
        IQueryable<Product> query = Query()
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt);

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
