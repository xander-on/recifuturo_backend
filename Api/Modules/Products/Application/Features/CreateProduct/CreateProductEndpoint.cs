using MediatR;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public static class CreateProductEndpoint
{
    public static void MapCreateProduct(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPost("/", async (
            CreateProductRequest request,
            ISender sender,
            CancellationToken ct
        ) =>
        {
            var result = await sender.Send(new CreateProductCommand(request), ct);
            return Results.Created($"/api/v1/products/{result.Id}", new
            {
                message = "Producto creado exitosamente",
                data = result.Id
            });
        })
        .WithName("CreateProduct");
}
