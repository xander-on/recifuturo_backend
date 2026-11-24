using Api.Modules.Shared.Domain;

namespace Api.Modules.Products.Domain;

public class ProductPrice : Base
{
    public Guid ProductId { get; private set; }
    public Guid UnitMeasureId { get; private set; }

    public decimal? ValueA { get; private set; }
    public decimal? ValueB { get; private set; }
    public decimal? ValueC { get; private set; }
    public decimal? ValueD { get; private set; }

    private ProductPrice() { }

    private ProductPrice(
        Guid productId,
        Guid unitMeasureId,
        decimal? a,
        decimal? b,
        decimal? c,
        decimal? d)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        UnitMeasureId = unitMeasureId;
        ValueA = a;
        ValueB = b;
        ValueC = c;
        ValueD = d;
    }

    public static ProductPrice Create(
        Guid productId,
        Guid unitMeasureId,
        decimal? a,
        decimal? b,
        decimal? c,
        decimal? d
    )
    {
        Validate(a, "ValueA");
        Validate(b, "ValueB");
        Validate(c, "ValueC");
        Validate(d, "ValueD");
        return new ProductPrice(productId, unitMeasureId, a, b, c, d);
    }

    public static ProductPrice CreateTransient(
        Guid productId,
        Guid unitMeasureId,
        decimal? a,
        decimal? b,
        decimal? c,
        decimal? d
    )
    {
        var price = Create(productId, unitMeasureId, a, b, c, d);
        price.Id = Guid.Empty;
        return price;
    }

    public void Update(
        Guid? unitMeasureId,
        decimal? a,
        decimal? b,
        decimal? c,
        decimal? d
    )
    {
        if (a.HasValue) Validate(a, "ValueA");
        if (b.HasValue) Validate(b, "ValueB");
        if (c.HasValue) Validate(c, "ValueC");
        if (d.HasValue) Validate(d, "ValueD");

        if (unitMeasureId.HasValue && unitMeasureId.Value != Guid.Empty)
            UnitMeasureId = unitMeasureId.Value;

        if (a.HasValue) ValueA = a;
        if (b.HasValue) ValueB = b;
        if (c.HasValue) ValueC = c;
        if (d.HasValue) ValueD = d;
    }

    private static void Validate(decimal? value, string name)
    {
        if (value.HasValue && value < 0)
            throw new ArgumentException($"{name} no puede ser negativo");
    }
}
