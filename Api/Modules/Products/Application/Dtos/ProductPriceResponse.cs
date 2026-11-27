using Api.Modules.Products.Domain;
using Api.Modules.UnitMeasures.Application.Dtos;

namespace Api.Modules.Products.Application.Dtos;

public record ProductPriceResponse(
    Guid Id,
    decimal? Low,
    decimal? Normal,
    decimal? High,
    UnitMeasureResponse? UnitMeasure
);

public static class ProductPriceMapper
{
    public static ProductPriceResponse ToResponse(
        this ProductPrice price,
        UnitMeasureResponse? unitMeasure
    )
        => new(
            price.Id,
            price.Low,
            price.Normal,
            price.High,
            unitMeasure
        );
}
