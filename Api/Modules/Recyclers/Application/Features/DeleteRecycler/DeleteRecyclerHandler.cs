using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.DeleteRecycler;

public class DeleteRecyclerHandler(IRecyclerRepository repository)
    : IRequestHandler<DeleteRecyclerCommand, Guid>
{
    public async Task<Guid> Handle(
        DeleteRecyclerCommand command,
        CancellationToken ct
    )
    {
        var recycler = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new KeyNotFoundException($"Reciclador con ID {command.Id} no encontrado.");

        if (recycler.IsDeleted)
            throw new BadRequestException($"Reciclador con ID {command.Id} ya ha sido eliminado.");

        var deletedRecycler = await repository.DeleteAsync(recycler, ct);

        return deletedRecycler.Id;
    }
}
