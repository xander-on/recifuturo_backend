using Api.Modules.Products.Application.Contracts;
using MediatR;

namespace Api.Modules.Products.Application.Features.DeleteProduct;

public class DeleteProductHandler(IProductRepository repository)
    : IRequestHandler<DeleteProductCommand, Guid>
{
    public async Task<Guid> Handle(
        DeleteProductCommand command,
        CancellationToken ct
    )
    {
        var product = await repository.GetByIdAsync(command.Id, ct)
            ?? throw new KeyNotFoundException($"Producto con ID {command.Id} no encontrado.");

        var deletedProduct = await repository.DeleteAsync(product, ct);

        return deletedProduct.Id;
    }
}
