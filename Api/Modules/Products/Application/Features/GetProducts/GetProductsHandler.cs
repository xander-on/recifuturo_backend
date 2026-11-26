using System.Text.Json;
using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Application.Dtos;
using Api.Modules.Shared.Application.Helpers;
using MediatR;

namespace Api.Modules.Products.Application.Features.GetProducts;

public class GetProductsHandler(
    IProductRepository repository,
    IUnitMeasureProvider unitMeasureProvider
): IRequestHandler<GetProductsQuery, GetProductsResponse>
{
    public async Task<GetProductsResponse> Handle(
        GetProductsQuery query,
        CancellationToken ct
    )
    {
        var request = query.Request;

        var (products, total) = await repository.GetFilteredAsync(
            request.Id,
            request.Page,
            request.Size,
            ct
        );

        var allUnitMeasures = await unitMeasureProvider.GetUnitMeasuresAsync(ct);

        var data = new List<ProductResponse>();

        foreach (var product in products)
            data.Add(product.ToResponse(allUnitMeasures));
            
        // ConsoleHelper.Print(data);

        return new GetProductsResponse(
            data,
            request.Page,
            request.Size,
            total
        );
    }
}
