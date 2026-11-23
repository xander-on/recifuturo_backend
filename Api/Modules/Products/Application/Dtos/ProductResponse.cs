using Api.Modules.Products.Domain;

namespace Api.Modules.Products.Application.Dtos;

public record CreateProductResponse(Guid Id);


public record ProductResponse(
    Guid Id,
    string Name,
    bool IsActive,
    List<ProductPriceResponse> Prices
);


public static class ProductMapper
{

    public static ProductResponse ToResponse(this Product product)
        => new(
            product.Id,
            product.Name,
            product.IsActive,
            product.Prices.Select(p => p.ToResponse()).ToList()
        );
}