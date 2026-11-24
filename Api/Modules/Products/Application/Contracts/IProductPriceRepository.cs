using Api.Modules.Products.Domain;
using Api.Modules.Shared.Application.Contracts;

namespace Api.Modules.Products.Application.Contracts;

public interface IProductPriceRepository : IRepository<ProductPrice>
{
    Task<ProductPrice?> GetPriceByIdAsync(Guid priceId, CancellationToken ct);
}
