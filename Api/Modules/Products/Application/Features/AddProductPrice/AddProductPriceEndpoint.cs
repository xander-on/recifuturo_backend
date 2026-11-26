using MediatR;

namespace Api.Modules.Products.Application.Features.AddProductPrice;

public static class AddProductPriceEndpoint
{
    public static void MapAddProductPrice(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPost("/{id}/prices", AddProductPrice);

    private static async Task<IResult> AddProductPrice(
        Guid id,
        AddProductPriceRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new AddProductPriceCommand(id, request);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
