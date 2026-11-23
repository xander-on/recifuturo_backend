using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Recyclers.Application.Dtos;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.GetRecyclers;

public class GetRecyclersHandler(IRecyclerRepository repository)
    : IRequestHandler<GetRecyclersQuery, List<RecyclerResponse>>
{
    public async Task<List<RecyclerResponse>> Handle(
        GetRecyclersQuery query,
        CancellationToken ct
    ) => await repository.GetAllAsync(ct);
}
