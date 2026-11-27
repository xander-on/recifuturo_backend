using MediatR;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public record CreateProductRequest(
    string Name,
    CreateProductPriceRequest Price
);

public record CreateProductPriceRequest(
    decimal? PriceLow,
    decimal PriceNormal,
    decimal? PriceHigh,
    Guid UnitMeasureId
);

public record CreateProductCommand(CreateProductRequest Product)
    : IRequest<Guid>;
