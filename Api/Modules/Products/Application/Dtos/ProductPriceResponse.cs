using Api.Modules.Products.Domain;

namespace Api.Modules.Products.Application.Dtos;


public record ProductPriceResponse(
    Guid Id,
    decimal? ValueA,
    decimal? ValueB,
    decimal? ValueC,
    decimal? ValueD,
    Guid? UnitMeasureId
);



public static class ProductPriceMapper
{
    public static ProductPriceResponse ToResponse(
        this ProductPrice price
    )
        => new(
            price.Id,
            price.ValueA,
            price.ValueB,
            price.ValueC,
            price.ValueD,
            price.UnitMeasureId
        );
}