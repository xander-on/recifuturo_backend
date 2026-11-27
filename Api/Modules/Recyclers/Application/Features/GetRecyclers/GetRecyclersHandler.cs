using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Shared.Application.Dtos;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.GetRecyclers;

public class GetRecyclersHandler(IRecyclerRepository repository)
    : IRequestHandler<GetRecyclersQuery, Paginated<RecyclerResponse>>
{
    public async Task<Paginated<RecyclerResponse>> Handle(
        GetRecyclersQuery query,
        CancellationToken ct
    ) 
    {
        var request = query.Request;

        var (recyclers, total) = await repository.GetFilteredAsync(
            request.Id,
            request.Page,
            request.Size,
            ct
        );

        var data = new List<RecyclerResponse>();

        foreach(var recycler in recyclers)
            data.Add(recycler.ToResponse());

        return new Paginated<RecyclerResponse>(
            data,
            request.Page,
            request.Size,
            total
        );
    }
}
