using MediatR;

namespace Api.Modules.Shared.Application.Features.HealthCheck;

public record HealthCheckQuery() : IRequest<string>;
