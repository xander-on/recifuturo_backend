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
        var productName   = command.Name?.Trim().ToUpper();
        var productActive = command.IsActive;
        var productPrices  = command.Prices;

        var product = await repository.GetByIdAsync(productId, ct)
            ?? throw new KeyNotFoundException($"Producto con ID {productId} no encontrado.");


        if (productName != null)
        {
            var existName = await repository.ExistsByNameAsync(productName, command.Id, ct);
            if(existName) throw new ConflictException($"El producto '{productName}' ya existe.");
        }


        if (productPrices != null)
            product.UpdatePrice(
                unitMeasureId : productPrices.UnitMeasureId,
                priceLow      : productPrices.PriceLow,
                priceNormal   : productPrices.PriceNormal,
                priceHigh     : productPrices.PriceHigh
            );
        
        product.Update(
            productName, 
            productActive
        );

        var updatedProduct = await repository.UpdateAsync(product, ct);
        return updatedProduct.Id;
    }
}
