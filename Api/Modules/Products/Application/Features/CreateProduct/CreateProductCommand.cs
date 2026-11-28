using MediatR;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public record CreatePriceRequest(
    Guid UnitMeasureId,
    decimal PriceNormal,
    decimal? PriceLow,
    decimal? PriceHigh
);

public record CreateProductRequest(
    string Name,
    CreatePriceRequest Prices
);


public record CreateProductCommand(CreateProductRequest Product)
    : IRequest<Guid>;
