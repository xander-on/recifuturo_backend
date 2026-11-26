using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Domain;
using MediatR;

namespace Api.Modules.Products.Application.Features.AddProductPrice;

public class AddProductPriceHandler(IProductRepository repository)
    : IRequestHandler<AddProductPriceCommand, Guid>
{
    public async Task<Guid> Handle(AddProductPriceCommand command, CancellationToken ct)
    {
        var product = await repository.GetByIdAsync(command.ProductId, ct)
            ?? throw new KeyNotFoundException(
                $"Producto con ID {command.ProductId} no encontrado."
            );

        var price = ProductPrice.Create(
            product.Id,
            command.Price.UnitMeasureId,
            command.Price.ValueA,
            command.Price.ValueB,
            command.Price.ValueC,
            command.Price.ValueD
        );

        product.AddPrice(price);
        await repository.UpdateAsync(product, ct);

        return price.Id;
    }
}
