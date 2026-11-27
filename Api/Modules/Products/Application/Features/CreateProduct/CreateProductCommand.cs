using MediatR;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public record CreateProductRequest(
    string Name,
    CreateProductPriceRequest Price
);

public record CreateProductPriceRequest(
    decimal? Low,
    decimal? Normal,
    decimal? High,
    Guid UnitMeasureId
);

public record CreateProductCommand(CreateProductRequest Product) : IRequest<Guid>;
