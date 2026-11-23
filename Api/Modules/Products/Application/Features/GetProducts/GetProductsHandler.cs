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
        var (data, total) = await repository.GetPagedAsync(request.Page, request.PageSize, ct);

        return new GetProductsResponse(
            data,
            request.Page,
            request.PageSize,
            total
        );
    }
}
