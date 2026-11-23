using MediatR;

namespace Api.Modules.Recyclers.Application.Features.UpdateRecycler;

public static class UpdateRecyclerEndpoint
{
    public static void MapUpdateRecycler(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPatch("/{id}", async (
            Guid id,
            UpdateRecyclerRequest request,
            ISender sender,
            CancellationToken ct
        ) =>
        {
            var result = await sender.Send(new UpdateRecyclerCommand(id, request), ct);
            return Results.Ok(result);
        });
}
