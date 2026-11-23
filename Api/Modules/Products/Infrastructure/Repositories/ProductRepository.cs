using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Application.Dtos;
using Api.Modules.Products.Domain;
using Api.Modules.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Modules.Products.Infrastructure.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct)
    {
        var cleanName = name.Trim().ToUpper();
        return await context.Products.AnyAsync(x => x.Name.ToUpper() == cleanName, ct);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken ct)
    {
        await context.Products.AddAsync(product, ct);
        await context.SaveChangesAsync(ct);
        return product;
    }

    public async Task<(List<ProductResponse> Data, int Total)> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken ct
    )
    {
        var query = context.Products
            .AsNoTracking()
            .Include(p => p.Prices)
            .OrderBy(p => p.CreatedAt);

        var total = await query.CountAsync(ct);

        var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductResponse(
                p.Id,
                p.Name,
                p.Prices.Select(pp => new ProductPriceResponse(
                    pp.ValueA,
                    pp.ValueB,
                    pp.ValueC,
                    pp.ValueD,
                    pp.UnitMeasureId
                )).ToList(),
                p.Status.ToString(),
                p.Status == ProductStatus.Active
            ))
            .ToListAsync(ct);

        return (data, total);
    }
}
