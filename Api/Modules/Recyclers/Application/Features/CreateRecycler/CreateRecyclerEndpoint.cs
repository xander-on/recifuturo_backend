using MediatR;

namespace Api.Modules.Recyclers.Application.Features.CreateRecycler;

public static class CreateRecyclerEndpoint
{
    public static void MapCreateRecycler(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPost("/", CreateRecycler);

    private static async Task<IResult> CreateRecycler(
        CreateRecyclerRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new CreateRecyclerCommand(request);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
