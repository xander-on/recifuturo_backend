using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.UpdateRecycler;

public class UpdateRecyclerHandler(IRecyclerRepository repository)
    : IRequestHandler<UpdateRecyclerCommand, UpdateRecyclerResponse>
{
    public async Task<UpdateRecyclerResponse> Handle(
        UpdateRecyclerCommand command,
        CancellationToken ct
    )
    {
        var recycler = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new KeyNotFoundException($"Reciclador con ID {command.Id} no encontrado.");

        var request = command.Recycler;

        if (request.Name is not null &&
            await repository.NameExistsAsync(request.Name, command.Id, ct))
            throw new ConflictException($"El nombre '{request.Name}' ya está en uso.");

        if (request.Ci is not null &&
            await repository.CiExistsAsync(request.Ci, command.Id, ct))
            throw new ConflictException($"La CI '{request.Ci}' ya está en uso.");

        recycler.Update(request.Ci, request.Name, request.Alias, request.Gender);
        await repository.UpdateAsync(recycler, ct);

        return new UpdateRecyclerResponse(
            recycler.Id,
            recycler.Ci,
            recycler.Name,
            recycler.Alias,
            recycler.Gender
        );
    }
}
