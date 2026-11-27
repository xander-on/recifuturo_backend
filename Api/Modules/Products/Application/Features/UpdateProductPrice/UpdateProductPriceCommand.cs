using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProductPrice;

public record UpdateProductPriceRequest(
    Guid? UnitMeasureId,
    decimal? PriceLow,
    decimal? PriceNormal,
    decimal? PriceHigh
);

public record UpdateProductPriceCommand(
    Guid ProductId,
    UpdateProductPriceRequest Price
) : IRequest<Guid>;
