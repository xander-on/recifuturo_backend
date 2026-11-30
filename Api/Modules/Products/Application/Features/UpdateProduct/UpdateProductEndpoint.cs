using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProduct;

public static class UpdateProductEndpoint
{
    public static RouteHandlerBuilder MapUpdateProduct(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPatch("/{id}", UpdateProduct);

    private static async Task<IResult> UpdateProduct(
        Guid id,
        UpdateProductRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.IsActive,
            request.Prices
        );

        // var command = new UpdateProductCommand(id, request);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}

