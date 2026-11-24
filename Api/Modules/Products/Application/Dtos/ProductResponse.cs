using Api.Modules.Products.Domain;
using Api.Modules.UnitMeasures.Application.Dtos;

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

    public static ProductResponse ToResponse(
        this Product product,
        UnitMeasureResponse[] allUnitMeasures
    )
    {
        var prices = new List<ProductPriceResponse>();
        foreach(var price in product.Prices)
        {
            var unitMeasure = allUnitMeasures.FirstOrDefault(u => u.Id == price.UnitMeasureId);
            prices.Add(price.ToResponse(unitMeasure));
        }
        
        return new(
            product.Id,
            product.Name,
            product.IsActive,
            prices
        );
    }
}
