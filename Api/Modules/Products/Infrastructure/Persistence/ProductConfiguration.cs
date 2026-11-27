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

        entity.HasIndex(p => p.PriceId)
            .IsUnique();

        entity.HasOne(p => p.Price)
            .WithOne()
            .HasForeignKey<Product>(p => p.PriceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
