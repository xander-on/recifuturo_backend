using Api.Modules.Shared.Application.Exceptions;
using Api.Modules.UnitMeasures.Application.Contracts;
using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.DeleteUnitMeasure;

public class DeleteUnitMeasureHandler(IUnitMeasureRepository repository)
    : IRequestHandler<DeleteUnitMeasureCommand, Guid>
{
    public async Task<Guid> Handle(
        DeleteUnitMeasureCommand command,
        CancellationToken ct
    )
    {
        var unitMeasure = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new KeyNotFoundException($"Unidad de medida con ID {command.Id} no encontrada.");

        if (await repository.IsUsedAsync(command.Id, ct))
            throw new ConflictException($"La unidad de medida con ID {command.Id} está en uso.");

        var deletedUnitMeasure = await repository.DeleteAsync(unitMeasure, ct);

        return deletedUnitMeasure.Id;
    }
}
