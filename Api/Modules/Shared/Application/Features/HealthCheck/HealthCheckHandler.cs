using MediatR;

namespace Api.Modules.Shared.Application.Features.HealthCheck;

public class HealthCheckHandler : IRequestHandler<HealthCheckQuery, string>
{
    public Task<string> Handle(HealthCheckQuery request, CancellationToken ct)
        => Task.FromResult("ok");
}
