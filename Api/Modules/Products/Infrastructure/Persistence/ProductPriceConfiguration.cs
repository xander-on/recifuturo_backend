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

        entity.Property(p => p.ValueA).HasPrecision(18, 4);
        entity.Property(p => p.ValueB).HasPrecision(18, 4);
        entity.Property(p => p.ValueC).HasPrecision(18, 4);
        entity.Property(p => p.ValueD).HasPrecision(18, 4);

        entity.Property(p => p.ProductId).IsRequired();

        entity.HasOne<Product>()
            .WithMany(p => p.Prices)
            .HasForeignKey(p => p.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.Property(p => p.UnitMeasureId).IsRequired();
        entity.HasIndex(p => p.UnitMeasureId);
    }
}
