using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.CreateUnitMeasure;

public static class CreateUnitMeasureEndpoint
{
    public static void MapCreateUnitMeasure(this IEndpointRouteBuilder endpoints)
        => endpoints.MapPost("/", async (
            CreateUnitMeasureRequest request,
            ISender sender,
            CancellationToken ct
        ) =>
        {
            var result = await sender.Send(new CreateUnitMeasureCommand(request), ct);
            return Results.Created($"/api/v1/unit-measures/{result.Id}", result);
        })
        .WithName("CreateUnitMeasure");
}
