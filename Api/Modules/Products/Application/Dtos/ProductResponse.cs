namespace Api.Modules.Products.Application.Dtos;

public record CreateProductResponse(Guid Id);

public record ProductPriceResponse(
    decimal? ValueA,
    decimal? ValueB,
    decimal? ValueC,
    decimal? ValueD,
    Guid UnitMeasureId
);

public record ProductResponse(
    Guid Id,
    string Name,
    List<ProductPriceResponse> Prices,
    string Status,
    bool IsActive
);

public record GetProductsResponse(
    List<ProductResponse> Data,
    int Page,
    int PageSize,
    int Total
);
