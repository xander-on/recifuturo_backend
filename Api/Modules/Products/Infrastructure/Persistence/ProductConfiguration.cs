using Api.Modules.Products.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Modules.Products.Infrastructure.Persistence;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> entity)
    {
        entity.HasKey(p => p.Id);
        entity.HasQueryFilter(p => !p.IsDeleted);

        entity.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        entity.HasIndex(p => p.Name)
            .IsUnique()
            .HasFilter("is_deleted = 0");

        entity.HasMany(p => p.Prices)
            .WithOne()
            .HasForeignKey(pp => pp.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
