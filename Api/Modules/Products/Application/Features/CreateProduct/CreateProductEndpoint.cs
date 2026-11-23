using MediatR;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public static class CreateProductEndpoint
{
    public static void MapCreateProduct(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPost("/", CreateProduct)
            .WithName("CreateProduct");

    private static async Task<IResult> CreateProduct(
        CreateProductRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new CreateProductCommand(request);
        var result = await sender.Send(command, ct);
        return Results.Ok(new
        {
            message = "Producto creado exitosamente",
            data = result.Id
        });
    }
}
