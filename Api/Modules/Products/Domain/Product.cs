using Api.Modules.Shared.Domain;

namespace Api.Modules.Products.Domain;

public class Product : Base
{
    public string Name { get; private set; } = null!;
    public List<ProductPrice> Prices { get; private set; } = [];

    private Product() { }

    private Product(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public static Product Create(string name) => new(Guid.NewGuid(), name);

    public void AddPrice(ProductPrice price)
    {
        Prices.Add(price);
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
        Guid id,
        Guid? unitMeasureId,
        decimal? a,
        decimal? b,
        decimal? c,
        decimal? d
    )
    {
        GetPrice(id).Update(unitMeasureId, a, b, c, d);
    }

    public void DeletePrice(Guid id)
    {
        GetPrice(id).Delete();
    }

    private ProductPrice GetPrice(Guid id)
        => Prices.FirstOrDefault(p => p.Id == id && !p.IsDeleted)
            ?? throw new KeyNotFoundException(
                $"Precio con ID {id} no encontrado en el producto."
            );
}
