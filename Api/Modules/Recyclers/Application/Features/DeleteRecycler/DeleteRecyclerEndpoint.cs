using MediatR;

namespace Api.Modules.Recyclers.Application.Features.DeleteRecycler;

public static class DeleteRecyclerEndpoint
{
    public static void MapDeleteRecycler(this IEndpointRouteBuilder endpoints)
        => endpoints.MapDelete("/{id}", DeleteRecycler);

    private static async Task<IResult> DeleteRecycler(
        Guid id,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new DeleteRecyclerCommand(id);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
