using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Recyclers.Domain;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.CreateRecycler;

public class CreateRecyclerHandler(IRecyclerRepository repository)
    : IRequestHandler<CreateRecyclerCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateRecyclerCommand command,
        CancellationToken ct
    )
    {
        var request = command.Recycler;
        var cleanName = request.Name.Trim().ToUpper();

        if (await repository.ExistsByNameAsync(cleanName, null, ct))
            throw new ConflictException($"El reciclador '{cleanName}' ya existe.");

        var recycler = Recycler.Create(
            request.Ci,
            request.Name,
            request.Alias,
            request.Gender,
            request.Category ?? RecyclerCategory.Normal
        );

        var createdRecycler = await repository.AddAsync(recycler, ct);

        return createdRecycler.Id;
    }
}
