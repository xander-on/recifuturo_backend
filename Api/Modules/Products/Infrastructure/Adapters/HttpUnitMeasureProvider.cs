using Api.Modules.Products.Application.Contracts;
using Api.Modules.UnitMeasures.Application.Dtos;

namespace Api.Modules.Products.Infrastructure.Adapters;

public class HttpUnitMeasureProvider(HttpClient http) : IUnitMeasureProvider
{
    public async Task<UnitMeasureResponse[]> GetUnitMeasuresAsync(CancellationToken ct)
    {
        var response = await http.GetAsync(string.Empty, ct);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<UnitMeasureResponse[]>(ct) ?? [];
    }
}
