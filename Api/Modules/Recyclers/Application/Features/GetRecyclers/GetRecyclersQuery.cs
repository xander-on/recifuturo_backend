using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Shared.Application.Dtos;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.GetRecyclers;


public record GetRecyclersRequest(
    Guid? Id,
    int Page = 1,
    int Size = 10
);

public record GetRecyclersQuery(
    GetRecyclersRequest Request
) : IRequest<Paginated<RecyclerResponse>>;
