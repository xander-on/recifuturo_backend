using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.UpdateRecycler;

public class UpdateRecyclerHandler(IRecyclerRepository repository)
    : IRequestHandler<UpdateRecyclerCommand, Guid>
{
    public async Task<Guid> Handle(
        UpdateRecyclerCommand command,
        CancellationToken ct
    )
    {
        var recycler = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new KeyNotFoundException($"Reciclador con ID {command.Id} no encontrado.");

        var request = command.Recycler;

        if (request.Name is not null &&
            await repository.ExistsByNameAsync(request.Name, command.Id, ct))
            throw new ConflictException($"El nombre '{request.Name}' ya está en uso.");

        if (request.Ci is not null &&
            await repository.CiExistsAsync(request.Ci, command.Id, ct))
            throw new ConflictException($"La CI '{request.Ci}' ya está en uso.");

        recycler.Update(
            request.Ci,
            request.Name,
            request.Alias,
            request.Gender,
            request.Category
        );
        var updatedRecycler = await repository.UpdateAsync(recycler, ct);

        return updatedRecycler.Id;
    }
}
