using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.GetUnitMeasures;

public static class GetUnitMeasuresEndpoint
{
    public static void MapGetUnitMeasures(this IEndpointRouteBuilder endpoints)
        => endpoints.MapGet("/", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetUnitMeasuresQuery(), ct);
            return Results.Ok(result);
        });
}
