namespace Api.Modules.Products.Application.Dtos;

public record GetProductsResponse(
    List<ProductResponse> Data,
    int Page,
    int Size,
    int Total
);