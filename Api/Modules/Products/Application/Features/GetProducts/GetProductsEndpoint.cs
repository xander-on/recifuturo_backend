using MediatR;

namespace Api.Modules.Products.Application.Features.GetProducts;

public static class GetProductsEndpoint
{
    public static void MapGetProducts(this IEndpointRouteBuilder endpoints)
        => endpoints.MapGet("/", async (
            [AsParameters] GetProductsRequest request,
            ISender sender,
            CancellationToken ct
        ) =>
        {
            var result = await sender.Send(new GetProductsQuery(request), ct);
            return Results.Ok(result);
        });
}
