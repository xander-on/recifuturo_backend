using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProduct;


public record UpdatePriceRequest(
    Guid? UnitMeasureId,
    decimal? PriceNormal,
    decimal? PriceLow,
    decimal? PriceHigh
);

public record UpdateProductRequest(
    string? Name, 
    bool? IsActive,
    UpdatePriceRequest? Price
);

public record UpdateProductCommand(
    Guid Id, 
    UpdateProductRequest Product
): IRequest<Guid>;
