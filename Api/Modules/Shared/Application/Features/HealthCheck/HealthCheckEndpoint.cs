using MediatR;

namespace Api.Modules.Shared.Application.Features.HealthCheck;

public static class HealthCheckEndpoint
{
    public static void MapHealthCheck(this IEndpointRouteBuilder endpoints)
        => endpoints.MapGet("/health", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new HealthCheckQuery(), ct);
            return Results.Ok(result);
        })
        .WithTags("Health");
}
