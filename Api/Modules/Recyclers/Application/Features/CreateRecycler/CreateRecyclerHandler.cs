using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Recyclers.Domain;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.CreateRecycler;

public class CreateRecyclerHandler(IRecyclerRepository repository)
    : IRequestHandler<CreateRecyclerCommand, CreateRecyclerResponse>
{
    public async Task<CreateRecyclerResponse> Handle(
        CreateRecyclerCommand command,
        CancellationToken ct
    )
    {
        var request = command.Recycler;
        var cleanName = request.Name.Trim().ToUpper();

        if (await repository.NameExistsAsync(cleanName, null, ct))
            throw new ConflictException($"El reciclador '{cleanName}' ya existe.");

        var recycler = Recycler.Create(
            request.Ci,
            request.Name,
            request.Alias,
            request.Gender
        );

        await repository.AddAsync(recycler, ct);

        return new CreateRecyclerResponse(
            recycler.Id,
            recycler.Ci,
            recycler.Name,
            recycler.Alias,
            recycler.Gender
        );
    }
}
