using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.CreateUnitMeasure;

public static class CreateUnitMeasureEndpoint
{
    public static void MapCreateUnitMeasure(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPost("/", CreateUnitMeasure)
            .WithName("CreateUnitMeasure");

    private static async Task<IResult> CreateUnitMeasure(
        CreateUnitMeasureRequest request,
        ISender sender,
        CancellationToken ct
    )
    {
        var command = new CreateUnitMeasureCommand(request);
        var result = await sender.Send(command, ct);
        return Results.Ok(new { id = result });
    }
}
