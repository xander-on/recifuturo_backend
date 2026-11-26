using MediatR;

namespace Api.Modules.Products.Application.Features.AddProductPrice;

public record AddProductPriceRequest(
    Guid UnitMeasureId,
    decimal? ValueA,
    decimal? ValueB,
    decimal? ValueC,
    decimal? ValueD
);

public record AddProductPriceCommand(Guid ProductId, AddProductPriceRequest Price) : IRequest<Guid>;
