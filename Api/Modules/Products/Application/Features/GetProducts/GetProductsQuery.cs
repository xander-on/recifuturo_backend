using Api.Modules.Products.Application.Dtos;
using MediatR;

namespace Api.Modules.Products.Application.Features.GetProducts;

public record GetProductsRequest(
    int Page = 1,
    int Size = 10
);

public record GetProductsQuery(GetProductsRequest Request)
    : IRequest<GetProductsResponse>;
