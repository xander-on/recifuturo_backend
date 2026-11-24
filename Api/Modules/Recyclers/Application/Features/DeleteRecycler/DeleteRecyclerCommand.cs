using MediatR;

namespace Api.Modules.Recyclers.Application.Features.DeleteRecycler;

public record DeleteRecyclerCommand(Guid Id) : IRequest<Guid>;
