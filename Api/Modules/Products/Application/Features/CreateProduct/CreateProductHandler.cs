using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Domain;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public class CreateProductHandler(IProductRepository repository)
    : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProductCommand command,
        CancellationToken ct
    )
    {
        var request = command.Product;
        var cleanName = request.Name.Trim().ToUpper();

        if (await repository.ExistsByNameAsync(cleanName, Guid.Empty, ct))
            throw new ConflictException($"El producto '{cleanName}' ya existe.");

        var product = Product.Create(request.Name);

        foreach (var price in request.Prices)
        {
            product.AddPrice(ProductPrice.Create(
                product.Id,
                price.UnitMeasureId,
                price.ValueA,
                price.ValueB,
                price.ValueC,
                price.ValueD
            ));
        }

        var createdProduct = await repository.AddAsync(product, ct);

        return createdProduct.Id;
    }
}
