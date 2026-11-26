using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Application.Features.AddProductPrice;
using Api.Modules.Products.Application.Features.CreateProduct;
using Api.Modules.Products.Application.Features.DeleteProduct;
using Api.Modules.Products.Application.Features.GetProducts;
using Api.Modules.Products.Application.Features.UpdateProduct;
using Api.Modules.Products.Application.Features.UpdateProductPrice;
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
        services.AddScoped<IProductPriceRepository, ProductPriceRepository>();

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

        group.MapGetProducts();
        group.MapCreateProduct();
        group.MapAddProductPrice();
        group.MapUpdateProduct();
        group.MapUpdateProductPrice();
        group.MapDeleteProduct();

        return group;
    }
}
