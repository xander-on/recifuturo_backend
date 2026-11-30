using MediatR;

namespace Api.Modules.Products.Application.Features.DeleteProduct;

public static class DeleteProductEndpoint
{
    public static RouteHandlerBuilder MapDeleteProduct(this IEndpointRouteBuilder endpoints)
        => endpoints.MapDelete("/{id}", DeleteProduct);

    private static async Task<IResult> DeleteProduct(
        Guid id,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new DeleteProductCommand(id);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
