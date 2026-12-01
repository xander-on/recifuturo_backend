using Api.Modules.Shared.Domain;

namespace Api.Modules.Products.Domain;

public class Product : Base
{
    public string Name { get; private set; } = null!;
    public Guid PriceId { get; private set; }
    public ProductPrice Price { get; private set; } = null!;

    private Product() { }

    private Product(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public static Product Create(string name) 
        => new(
            Guid.NewGuid(), 
            name.ToUpper()
        );

    public void AddPrice(ProductPrice price)
    {
        if (PriceId != Guid.Empty)
            throw new InvalidOperationException("El producto ya tiene un precio.");

        Price = price;
        PriceId = price.Id;
    }

    public void Update(string? name, bool? isActive)
    {
        if (name is not null)
            Name = name.Trim().ToUpper();

        if (isActive is not null)
        {
            if (isActive.Value)
                Activate();
            else
                Deactivate();
        }
    }

    public void UpdatePrice(
        Guid? unitMeasureId,
        decimal? priceLow,
        decimal? priceNormal,
        decimal? priceHigh
    )
    {
        if (Price is null || Price.IsDeleted)
            throw new KeyNotFoundException("Precio no encontrado en el producto.");

        Price.Update(
            unitMeasureId, 
            priceLow, 
            priceNormal, 
            priceHigh
        );
    }
}
