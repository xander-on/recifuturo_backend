using Api.Modules.Shared.Domain;

namespace Api.Modules.Products.Domain;

public class ProductPrice : Base
{
    public Guid UnitMeasureId { get; private set; }

    public decimal? PriceLow { get; private set; }
    public decimal PriceNormal { get; private set; }
    public decimal? PriceHigh { get; private set; }

    private ProductPrice() { }

    private ProductPrice(
        Guid unitMeasureId,
        decimal? priceLow,
        decimal priceNormal,
        decimal? priceHigh
    )
    {
        Id            = Guid.NewGuid();
        UnitMeasureId = unitMeasureId;
        PriceLow      = priceLow;
        PriceNormal   = priceNormal;
        PriceHigh     = priceHigh;
    }

    public static ProductPrice Create(
        Guid unitMeasureId,
        decimal priceNormal,
        decimal? priceLow,
        decimal? priceHigh
    )
    {
        Validate(priceLow, "priceLow");
        Validate(priceNormal, "priceNormal");
        Validate(priceHigh, "priceHigh");
        return new ProductPrice(
            unitMeasureId,
            priceLow,
            priceNormal,
            priceHigh
        );
    }

    public void Update(
        Guid? unitMeasureId,
        decimal? priceLow,
        decimal? priceNormal,
        decimal? priceHigh
    )
    {
        if (priceLow.HasValue) Validate(priceLow, "priceLow");
        if (priceNormal.HasValue) Validate(priceNormal, "priceNormal");
        if (priceHigh.HasValue) Validate(priceHigh, "priceHigh");

        if (unitMeasureId.HasValue && unitMeasureId.Value != Guid.Empty)
            UnitMeasureId = unitMeasureId.Value;

        if (priceLow.HasValue)    PriceLow    = priceLow;
        if (priceNormal.HasValue) PriceNormal = priceNormal.Value;
        if (priceHigh.HasValue)   PriceHigh   = priceHigh;
    }

    private static void Validate(decimal? value, string name)
    {
        if (value.HasValue && value <= 0)
            throw new ArgumentException($"{name} debe ser mayor a 0");
    }
}
