using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.GetUnitMeasures;

public static class GetUnitMeasuresEndpoint
{
    public static void MapGetUnitMeasures(this IEndpointRouteBuilder endpoints)
        => endpoints.MapGet("/", GetUnitMeasures);

    private static async Task<IResult> GetUnitMeasures(ISender sender, CancellationToken ct)
    {
        var result = await sender.Send(new GetUnitMeasuresQuery(), ct);
        return Results.Ok(result);
    }
}
