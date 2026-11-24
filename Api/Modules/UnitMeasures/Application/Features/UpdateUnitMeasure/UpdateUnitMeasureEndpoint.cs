using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.UpdateUnitMeasure;

public static class UpdateUnitMeasureEndpoint
{
    public static void MapUpdateUnitMeasure(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPatch("/{id}", UpdateUnitMeasure);

    private static async Task<IResult> UpdateUnitMeasure(
        Guid id,
        UpdateUnitMeasureRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new UpdateUnitMeasureCommand(id, request);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
