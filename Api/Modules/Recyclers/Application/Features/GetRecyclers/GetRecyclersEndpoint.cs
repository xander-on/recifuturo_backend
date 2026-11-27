using MediatR;

namespace Api.Modules.Recyclers.Application.Features.GetRecyclers;

public static class GetRecyclersEndpoint
{
    public static void MapGetRecyclers(this IEndpointRouteBuilder endpoints)
        => endpoints.MapGet("/", GetRecyclers);

    private static async Task<IResult> GetRecyclers(
        [AsParameters] GetRecyclersRequest request,
        ISender sender, 
        CancellationToken ct
    )
    {
        var result = await sender.Send(
            new GetRecyclersQuery(request), 
            ct
        );
        return Results.Ok(result);
    }
}
