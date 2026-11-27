using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProductPrice;

public record UpdateProductPriceRequest(
    Guid? UnitMeasureId,
    decimal? Low,
    decimal? Normal,
    decimal? High
);

public record UpdateProductPriceCommand(
    Guid ProductId,
    UpdateProductPriceRequest Price
) : IRequest<Guid>;
