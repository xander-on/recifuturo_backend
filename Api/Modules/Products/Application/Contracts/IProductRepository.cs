using Api.Modules.Products.Application.Dtos;
using Api.Modules.Products.Domain;

namespace Api.Modules.Products.Application.Contracts;

public interface IProductRepository
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct);
    Task<Product> AddAsync(Product product, CancellationToken ct);
    Task<(List<ProductResponse> Data, int Total)> GetPagedAsync(int page, int pageSize, CancellationToken ct);
}
