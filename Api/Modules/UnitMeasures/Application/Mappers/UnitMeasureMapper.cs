using Api.Modules.UnitMeasures.Application.Dtos;
using Api.Modules.UnitMeasures.Domain;

namespace Api.Modules.UnitMeasures.Application.Mappers;

public static class UnitMeasureMapper
{
    public static UnitMeasureResponse ToResponse(this UnitMeasure unitMeasure)
        => new(
            unitMeasure.Id,
            unitMeasure.Name,
            unitMeasure.IsActive,
            unitMeasure.Abbreviation
        );
}