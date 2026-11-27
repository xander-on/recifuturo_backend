using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProductPrice;

public record UpdateProductPriceRequest(
    Guid? UnitMeasureId,
    decimal? ValueA,
    decimal? ValueB,
    decimal? ValueC,
    decimal? ValueD
);

public record UpdateProductPriceCommand(
    Guid ProductId,
    UpdateProductPriceRequest Price
) : IRequest<Guid>;
