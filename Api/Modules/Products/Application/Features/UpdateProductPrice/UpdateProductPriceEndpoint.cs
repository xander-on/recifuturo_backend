using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProductPrice;

public static class UpdateProductPriceEndpoint
{
    public static void MapUpdateProductPrice(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPatch("/prices/{priceId}", UpdateProductPrice);

    private static async Task<IResult> UpdateProductPrice(
        Guid priceId,
        UpdateProductPriceRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new UpdateProductPriceCommand(
            priceId,
            request
        );

        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
