using Api.Modules.Products.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Modules.Products.Infrastructure.Persistence;

public class ProductPriceConfiguration : IEntityTypeConfiguration<ProductPrice>
{
    public void Configure(EntityTypeBuilder<ProductPrice> entity)
    {
        entity.HasKey(p => p.Id);
        entity.HasQueryFilter(p => !p.IsDeleted);

        entity.Property(p => p.PriceLow).HasPrecision(18, 4);
        entity.Property(p => p.PriceNormal).HasPrecision(18, 4).IsRequired();
        entity.Property(p => p.PriceHigh).HasPrecision(18, 4);

        entity.Property(p => p.UnitMeasureId).IsRequired();
        entity.HasIndex(p => p.UnitMeasureId);
    }
}
