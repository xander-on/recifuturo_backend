namespace Api.Modules.UnitMeasures.Application.Dtos;

public record CreateUnitMeasureResponse(
    Guid Id, 
    string Name, 
    string? Abbreviation
);

public record UnitMeasureResponse(
    Guid Id,
    string Name,
    bool IsActive,
    string? Abbreviation = null
);
