using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.DeleteUnitMeasure;

public static class DeleteUnitMeasureEndpoint
{
    public static void MapDeleteUnitMeasure(this IEndpointRouteBuilder endpoints)
        => endpoints.MapDelete("/{id}", DeleteUnitMeasure);

    private static async Task<IResult> DeleteUnitMeasure(
        Guid id,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new DeleteUnitMeasureCommand(id);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
