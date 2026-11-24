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
        var product = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new KeyNotFoundException(
                $"Producto con ID {command.Id} no encontrado."
            );

        var cleanName = command.Product.Name?.Trim().ToUpper();

        if (cleanName is not null &&
            await repository.ExistsByNameAsync(cleanName, command.Id, ct))
            throw new ConflictException($"El producto '{cleanName}' ya existe.");

        product.Update(command.Product.Name, command.Product.IsActive);

        var updatedProduct = await repository.UpdateAsync(product, ct);

        return updatedProduct.Id;
    }
}
