using Api.Modules.Products.Application.Contracts;
using Api.Modules.Products.Domain;
using Api.Modules.Shared.Application.Exceptions;
using Api.Modules.Shared.Application.Helpers;
using Api.Modules.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Modules.Products.Application.Features.CreateProduct;

public class CreateProductHandler(
    IProductRepository repository,
    AppDbContext context
) : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProductCommand command,
        CancellationToken ct
    )
    {
        var request = command.Product;
        var prices = command.Product.Prices;

        var cleanName = request.Name.Trim().ToUpper();

        if (await repository.ExistsByNameAsync(cleanName, Guid.Empty, ct))
            throw new ConflictException($"El producto '{cleanName}' ya existe.");

        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        var price = ProductPrice.Create(
            prices.UnitMeasureId,
            prices.PriceNormal,
            prices.PriceLow,
            prices.PriceHigh
        );
        context.ProductPrices.Add(price);

        ConsoleHelper.Print(cleanName);

        var product = Product.Create(cleanName);
        product.AddPrice(price);
        context.Products.Add(product);

        await context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return product.Id;
    }
}
