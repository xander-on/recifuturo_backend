using MediatR;

namespace Api.Modules.Recyclers.Application.Features.CreateRecycler;

public static class CreateRecyclerEndpoint
{
    public static void MapCreateRecycler(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPost("/", async (
            CreateRecyclerRequest request,
            ISender sender,
            CancellationToken ct
        ) =>
        {
            var result = await sender.Send(new CreateRecyclerCommand(request), ct);
            return Results.Created($"/api/v1/recyclers/{result.Id}", result);
        });
}
