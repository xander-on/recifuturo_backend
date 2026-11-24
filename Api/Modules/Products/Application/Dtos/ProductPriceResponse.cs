using Api.Modules.Products.Domain;
using Api.Modules.UnitMeasures.Application.Dtos;

namespace Api.Modules.Products.Application.Dtos;

public record ProductPriceResponse(
    Guid Id,
    decimal? ValueA,
    decimal? ValueB,
    decimal? ValueC,
    decimal? ValueD,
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
            price.ValueA,
            price.ValueB,
            price.ValueC,
            price.ValueD,
            unitMeasure
        );
}
