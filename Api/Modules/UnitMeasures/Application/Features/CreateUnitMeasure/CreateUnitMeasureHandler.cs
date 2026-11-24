using Api.Modules.Shared.Application.Exceptions;
using Api.Modules.UnitMeasures.Application.Contracts;
using Api.Modules.UnitMeasures.Domain;
using MediatR;

namespace Api.Modules.UnitMeasures.Application.Features.CreateUnitMeasure;

public class CreateUnitMeasureHandler(IUnitMeasureRepository repository)
    : IRequestHandler<CreateUnitMeasureCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateUnitMeasureCommand command,
        CancellationToken ct
    )
    {
        var request = command.UnitMeasure;
        var cleanName = request.Name.Trim().ToUpper();

        if (await repository.ExistsByNameAsync(cleanName, null, ct))
            throw new ConflictException($"La unidad '{cleanName}' ya existe.");

        var unitMeasure = new UnitMeasure(request.Name, request.Abbreviation);
        var createdUnitMeasure = await repository.AddAsync(unitMeasure, ct);

        return createdUnitMeasure.Id;
    }
}
