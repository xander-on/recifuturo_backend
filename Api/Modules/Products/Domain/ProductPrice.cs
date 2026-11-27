using Api.Modules.Shared.Domain;

namespace Api.Modules.Products.Domain;

public class ProductPrice : Base
{
    public Guid UnitMeasureId { get; private set; }

    public decimal? Low { get; private set; }
    public decimal? Normal { get; private set; }
    public decimal? High { get; private set; }

    private ProductPrice() { }

    private ProductPrice(
        Guid unitMeasureId,
        decimal? low,
        decimal? normal,
        decimal? high
    )
    {
        Id = Guid.NewGuid();
        UnitMeasureId = unitMeasureId;
        Low = low;
        Normal = normal;
        High = high;
    }

    public static ProductPrice Create(
        Guid unitMeasureId,
        decimal? low,
        decimal? normal,
        decimal? high
    )
    {
        Validate(low, "Low");
        Validate(normal, "Normal");
        Validate(high, "High");
        return new ProductPrice(unitMeasureId, low, normal, high);
    }

    public void Update(
        Guid? unitMeasureId,
        decimal? low,
        decimal? normal,
        decimal? high
    )
    {
        if (low.HasValue) Validate(low, "Low");
        if (normal.HasValue) Validate(normal, "Normal");
        if (high.HasValue) Validate(high, "High");

        if (unitMeasureId.HasValue && unitMeasureId.Value != Guid.Empty)
            UnitMeasureId = unitMeasureId.Value;

        if (low.HasValue) Low = low;
        if (normal.HasValue) Normal = normal;
        if (high.HasValue) High = high;
    }

    private static void Validate(decimal? value, string name)
    {
        if (value.HasValue && value < 0)
            throw new ArgumentException($"{name} no puede ser negativo");
    }
}
