using Api.Modules.Products.Domain;
using Api.Modules.UnitMeasures.Application.Dtos;

namespace Api.Modules.Products.Application.Dtos;

public record ProductResponse(
    Guid Id,
    string Name,
    bool IsActive,
    ProductPriceResponse Price
);


public static class ProductMapper
{
    public static ProductResponse ToResponse(
        this Product product,
        UnitMeasureResponse[] allUnitMeasures
    )
    {
        var unitMeasure = allUnitMeasures
            .FirstOrDefault(u => u.Id == product.Price.UnitMeasureId);

        return new(
            product.Id,
            product.Name,
            product.IsActive,
            product.Price.ToResponse(unitMeasure)
        );
    }
}
