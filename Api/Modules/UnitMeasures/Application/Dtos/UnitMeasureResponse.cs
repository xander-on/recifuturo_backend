namespace Api.Modules.UnitMeasures.Application.Dtos;

public record UnitMeasureResponse(
    Guid Id,
    string Name,
    bool IsActive,
    string? Abbreviation = null
);
