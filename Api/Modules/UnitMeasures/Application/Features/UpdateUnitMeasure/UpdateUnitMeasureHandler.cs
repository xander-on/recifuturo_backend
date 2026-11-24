using Api.Modules.Shared.Application.Exceptions;
using Api.Modules.UnitMeasures.Application.Contracts;
using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.UpdateUnitMeasure;

public class UpdateUnitMeasureHandler(IUnitMeasureRepository repository)
    : IRequestHandler<UpdateUnitMeasureCommand, Guid>
{
    public async Task<Guid> Handle(
        UpdateUnitMeasureCommand command,
        CancellationToken ct
    )
    {
        var unitMeasure = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new KeyNotFoundException($"Unidad de medida con ID {command.Id} no encontrada.");

        var request = command.UnitMeasure;
        var cleanName = request.Name?.Trim().ToUpper();

        if (cleanName is not null &&
            await repository.ExistsByNameAsync(cleanName, command.Id, ct))
            throw new ConflictException($"La unidad '{cleanName}' ya existe.");

        unitMeasure.Update(request.Name, request.Abbreviation, request.IsActive);
        var updatedUnitMeasure = await repository.UpdateAsync(unitMeasure, ct);

        return updatedUnitMeasure.Id;
    }
}
