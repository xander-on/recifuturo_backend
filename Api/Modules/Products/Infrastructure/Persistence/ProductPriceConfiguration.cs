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

        entity.Property(p => p.Low).HasPrecision(18, 4);
        entity.Property(p => p.Normal).HasPrecision(18, 4);
        entity.Property(p => p.High).HasPrecision(18, 4);

        entity.Property(p => p.UnitMeasureId).IsRequired();
        entity.HasIndex(p => p.UnitMeasureId);
    }
}
