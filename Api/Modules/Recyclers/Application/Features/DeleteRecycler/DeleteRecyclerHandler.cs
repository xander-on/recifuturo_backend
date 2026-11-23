using Api.Modules.Recyclers.Application.Contracts;
using Api.Modules.Recyclers.Application.Dtos;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Recyclers.Application.Features.DeleteRecycler;

public class DeleteRecyclerHandler(IRecyclerRepository repository)
    : IRequestHandler<DeleteRecyclerCommand, DeleteRecyclerResponse>
{
    public async Task<DeleteRecyclerResponse> Handle(
        DeleteRecyclerCommand command,
        CancellationToken ct
    )
    {
        var recycler = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new KeyNotFoundException($"Reciclador con ID {command.Id} no encontrado.");

        if (recycler.IsDeleted)
            throw new BadRequestException($"Reciclador con ID {command.Id} ya ha sido eliminado.");

        await repository.DeleteAsync(recycler, ct);
        return new DeleteRecyclerResponse(command.Id);
    }
}
