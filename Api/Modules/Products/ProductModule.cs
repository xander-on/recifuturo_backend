using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Application.Features.CreateProduct;
using Api.Modules.Products.Application.Features.DeleteProduct;
using Api.Modules.Products.Application.Features.GetProducts;
using Api.Modules.Products.Application.Features.UpdateProduct;
using Api.Modules.Products.Infrastructure.Adapters;
using Api.Modules.Products.Infrastructure.Repositories;

namespace Api.Modules.Products;

public static class ProductModule
{
    public static IServiceCollection ProductServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddScoped<IProductRepository, ProductRepository>();

        services.AddHttpClient<IUnitMeasureProvider, HttpUnitMeasureProvider>(client =>
        {
            client.BaseAddress = new Uri(
                configuration["Services:UnitMeasures:BaseUrl"]!
            );
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        return services;
    }


    public static IEndpointRouteBuilder ProductEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("api/v1/products")
            .WithTags("Products");

        group.MapGetProducts().RequireAuthorization("ViewersOnly","UsersOnly");
        group.MapCreateProduct().RequireAuthorization("UsersOnly");
        group.MapUpdateProduct().RequireAuthorization("UsersOnly");
        group.MapDeleteProduct().RequireAuthorization("UsersOnly");

        return group;
    }
}
