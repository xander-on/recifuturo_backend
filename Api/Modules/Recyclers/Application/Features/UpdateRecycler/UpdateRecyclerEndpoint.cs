using MediatR;

namespace Api.Modules.Recyclers.Application.Features.UpdateRecycler;

public static class UpdateRecyclerEndpoint
{
    public static void MapUpdateRecycler(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPatch("/{id}", UpdateRecycler);

    private static async Task<IResult> UpdateRecycler(
        Guid id,
        UpdateRecyclerRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new UpdateRecyclerCommand(id, request);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
