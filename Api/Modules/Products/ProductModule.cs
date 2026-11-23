using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Application.Features.CreateProduct;
using Api.Modules.Products.Application.Features.GetProducts;
using Api.Modules.Products.Infrastructure.Repositories;

namespace Api.Modules.Products;

public static class ProductModule
{
    public static IServiceCollection ProductServices(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        return services;
    }

    public static IEndpointRouteBuilder ProductEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("api/v1/products")
            .WithTags("Products");

        group.MapGetProducts();
        group.MapCreateProduct();

        return group;
    }
}
