using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Domain;
using Api.Modules.Shared.Infrastructure.Persistence;
using Api.Modules.Shared.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Api.Modules.Products.Infrastructure.Repositories;

public class ProductPriceRepository(AppDbContext context)
    : Repository<ProductPrice>(context), IProductPriceRepository
{
    public async Task<ProductPrice?> GetPriceByIdAsync(
        Guid priceId,
        CancellationToken ct
    )
    {
        return await _context.ProductPrices
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == priceId && !p.IsDeleted, ct);
    }
}
