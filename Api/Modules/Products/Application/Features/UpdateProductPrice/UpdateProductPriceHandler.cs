using Api.Modules.Products.Application.Contracts;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProductPrice;

public class UpdateProductPriceHandler(IProductRepository productRepository)
    : IRequestHandler<UpdateProductPriceCommand, Guid>
{
    public async Task<Guid> Handle(
        UpdateProductPriceCommand command,
        CancellationToken ct
    )
    {
        var product = await productRepository.GetByIdAsync(command.ProductId, ct)
            ?? throw new KeyNotFoundException(
                $"Producto con ID {command.ProductId} no encontrado."
            );

        product.UpdatePrice(
            command.Price.UnitMeasureId,
            command.Price.PriceLow,
            command.Price.PriceNormal,
            command.Price.PriceHigh
        );

        await productRepository.UpdateAsync(product, ct);

        return product.Price.Id;
    }
}
