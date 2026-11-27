using Api.Modules.Recyclers.Domain;
using Api.Modules.Shared.Domain;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.UpdateRecycler;

public record UpdateRecyclerRequest(
    string? Ci,
    string? Name,
    string? Alias,
    Gender? Gender,
    RecyclerCategory? Category
);

public record UpdateRecyclerCommand(Guid Id, UpdateRecyclerRequest Recycler)
    : IRequest<Guid>;
