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
}
