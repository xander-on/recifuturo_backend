using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.GetUnitMeasuresByIds;

public static class GetUnitMeasuresByIdsEndpoint
{
    public static void MapGetUnitMeasuresByIds(this IEndpointRouteBuilder endpoints)
        => endpoints.MapGet("/by-ids", GetUnitMeasuresByIds);

    private static async Task<IResult> GetUnitMeasuresByIds(
        Guid[] ids,
        ISender sender,
        CancellationToken ct
    )
    {
        var result = await sender.Send(new GetUnitMeasuresByIdsQuery(ids), ct);
        return Results.Ok(result);
    }
}
