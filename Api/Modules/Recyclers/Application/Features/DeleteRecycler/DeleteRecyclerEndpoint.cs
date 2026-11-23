using MediatR;

namespace Api.Modules.Recyclers.Application.Features.DeleteRecycler;

public static class DeleteRecyclerEndpoint
{
    public static void MapDeleteRecycler(this IEndpointRouteBuilder endpoints)
        => endpoints.MapDelete("/{id}", async (
            Guid id,
            ISender sender,
            CancellationToken ct
        ) =>
        {
            var result = await sender.Send(new DeleteRecyclerCommand(id), ct);
            return Results.Ok(result);
        });
}
