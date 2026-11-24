using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Shared.Domain;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.UpdateRecycler;

public record UpdateRecyclerRequest(string? Ci, string? Name, string? Alias, Gender? Gender);

public record UpdateRecyclerCommand(Guid Id, UpdateRecyclerRequest Recycler)
    : IRequest<UpdateRecyclerResponse>;
