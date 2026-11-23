using Api.Modules.Products.Application.Dtos;
using MediatR;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public record CreateProductRequest(
    string Name,
    List<CreateProductPriceRequest> Prices
);

public record CreateProductPriceRequest(
    decimal? ValueA,
    decimal? ValueB,
    decimal? ValueC,
    decimal? ValueD,
    Guid UnitMeasureId
);

public record CreateProductCommand(CreateProductRequest Product) : IRequest<CreateProductResponse>;
