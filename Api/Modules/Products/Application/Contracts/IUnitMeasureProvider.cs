using Api.Modules.UnitMeasures.Application.Dtos;

namespace Api.Modules.Products.Application.Contracts;

public interface IUnitMeasureProvider
{
    Task<UnitMeasureResponse[]> GetUnitMeasuresAsync(CancellationToken ct);
}
