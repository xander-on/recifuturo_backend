using Api.Modules.Products.Application.Contracts;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProductPrice;

public class UpdateProductPriceHandler(
    IProductRepository productRepository,
    IProductPriceRepository priceRepository
) : IRequestHandler<UpdateProductPriceCommand, Guid>
{
    public async Task<Guid> Handle(
        UpdateProductPriceCommand command,
        CancellationToken ct
    )
    {
        var price = await priceRepository.GetPriceByIdAsync(command.PriceId, ct)
            ?? throw new KeyNotFoundException(
                $"Precio con ID {command.PriceId} no encontrado."
            );

        var product = await productRepository.GetByIdAsync(price.ProductId, ct)
            ?? throw new KeyNotFoundException(
                $"Producto con ID {price.ProductId} no encontrado."
            );

        product.UpdatePrice(
            command.PriceId,
            command.Price.UnitMeasureId,
            command.Price.ValueA,
            command.Price.ValueB,
            command.Price.ValueC,
            command.Price.ValueD
        );

        await productRepository.UpdateAsync(product, ct);

        return command.PriceId;
    }
}
