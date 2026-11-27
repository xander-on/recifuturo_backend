using Api.Modules.Products.Domain;
using Api.Modules.Shared.Application.Contracts;

namespace Api.Modules.Products.Application.Contracts;

public interface IProductRepository : IRepository<Product>
{
    Task<bool> ExistsByNameAsync(
        string name, 
        Guid excludeId, 
        CancellationToken ct
    );
    
    Task<(List<Product> Data, int Total)> GetFilteredAsync(
        Guid? id, 
        int page, 
        int size, 
        CancellationToken ct
    );
}
