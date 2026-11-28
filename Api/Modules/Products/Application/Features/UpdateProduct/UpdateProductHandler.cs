using Api.Modules.Products.Application.Contracts;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProduct;

public class UpdateProductHandler(IProductRepository repository)
    : IRequestHandler<UpdateProductCommand, Guid>
{
    public async Task<Guid> Handle(
        UpdateProductCommand command,
        CancellationToken ct
    )
    {
        var productId     = command.Id;
        var productName   = command.Product.Name?.Trim().ToUpper();
        var productActive = command.Product.IsActive;
        var productPrice  = command.Product.Price;

        var product = await repository.GetByIdAsync(productId, ct)
            ?? throw new KeyNotFoundException($"Producto con ID {productId} no encontrado.");


        if (productName != null)
        {
            var existName = await repository.ExistsByNameAsync(productName, command.Id, ct);
            if(existName) throw new ConflictException($"El producto '{productName}' ya existe.");
        }


        if (productPrice != null)
            product.UpdatePrice(
                unitMeasureId : productPrice.UnitMeasureId,
                priceLow      : productPrice.PriceLow,
                priceNormal   : productPrice.PriceNormal,
                priceHigh     : productPrice.PriceHigh
            );
        
        product.Update(
            productName, 
            productActive
        );

        var updatedProduct = await repository.UpdateAsync(product, ct);
        return updatedProduct.Id;
    }
}
