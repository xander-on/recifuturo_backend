using Api.Modules.UnitMeasures.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Modules.UnitMeasures.Infrastructure.Persistence;

public class UnitMeasureConfiguration : IEntityTypeConfiguration<UnitMeasure>
{
    public void Configure(EntityTypeBuilder<UnitMeasure> entity)
    {
        entity.HasKey(u => u.Id);
        entity.HasQueryFilter(u => !u.IsDeleted);

        entity.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);

        entity.HasIndex(u => u.Name)
            .IsUnique()
            .HasFilter("is_deleted = 0");

        entity.Property(u => u.Abbreviation)
            .HasMaxLength(10)
            .IsRequired(false);
    }
}
