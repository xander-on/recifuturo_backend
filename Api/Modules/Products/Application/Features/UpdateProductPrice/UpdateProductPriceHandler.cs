using Api.Modules.Products.Application.Contracts;
using Api.Modules.Shared.Application.Exceptions;
using MediatR;

namespace Api.Modules.Products.Application.Features.UpdateProductPrice;

public class UpdateProductPriceHandler(IProductRepository repository)
    : IRequestHandler<UpdateProductPriceCommand, Guid>
{
    public async Task<Guid> Handle(
        UpdateProductPriceCommand command,
        CancellationToken ct
    )
    {
        var product = await repository.GetByIdAsync(command.ProductId, ct)
            ?? throw new KeyNotFoundException(
                $"Producto con ID {command.ProductId} no encontrado."
            );

        product.UpdatePrice(
            command.PriceId,
            command.Price.UnitMeasureId,
            command.Price.ValueA,
            command.Price.ValueB,
            command.Price.ValueC,
            command.Price.ValueD
        );

        await repository.UpdateAsync(product, ct);

        return command.PriceId;
    }
}
