using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Application.Dtos;
using MediatR;

namespace Api.Modules.Products.Application.Features.GetProducts;

public class GetProductsHandler(IProductRepository repository)
    : IRequestHandler<GetProductsQuery, GetProductsResponse>
{
    public async Task<GetProductsResponse> Handle(
        GetProductsQuery query,
        CancellationToken ct
    )
    {
        var request = query.Request;
        
        var (products, total) = await repository.GetPagedAsync(
            request.Page,
            request.Size,
            ct
        );

        var data = products
            .Select(product => product.ToResponse())
            .ToList();

        return new GetProductsResponse(
            data,
            request.Page,
            request.Size,
            total
        );
    }
}
