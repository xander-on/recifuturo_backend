using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProductPrice;

public static class UpdateProductPriceEndpoint
{
    public static void MapUpdateProductPrice(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPatch("/{productId}/prices/{priceId}", UpdateProductPrice);

    private static async Task<IResult> UpdateProductPrice(
        Guid productId,
        Guid priceId,
        UpdateProductPriceRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new UpdateProductPriceCommand(productId, priceId, request);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
