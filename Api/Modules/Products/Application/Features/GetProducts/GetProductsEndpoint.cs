using MediatR;

namespace Api.Modules.Products.Application.Features.GetProducts;

public static class GetProductsEndpoint
{
    public static RouteHandlerBuilder MapGetProducts(this IEndpointRouteBuilder endpoints)
        => endpoints.MapGet("/", GetProducts);

    private static async Task<IResult> GetProducts(
        [AsParameters] GetProductsRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var result = await sender.Send(
            new GetProductsQuery(request), 
            ct
        );
        
        return Results.Ok(result);
    }
}
