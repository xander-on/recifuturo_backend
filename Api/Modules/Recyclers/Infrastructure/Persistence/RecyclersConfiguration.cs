using Api.Modules.Recyclers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Modules.Recyclers.Infrastructure.Persistence;

public class RecyclersConfiguration : IEntityTypeConfiguration<Recycler>
{
    public void Configure(EntityTypeBuilder<Recycler> builder)
    {
        builder.HasKey(r => r.Id);
        builder.HasQueryFilter(r => !r.IsDeleted);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Alias).HasMaxLength(100);
        builder.Property(r => r.Gender).IsRequired();
        builder.Property(r => r.Category)
            .IsRequired()
            .HasDefaultValue(RecyclerCategory.Normal)
            .HasSentinel((RecyclerCategory)0);
    }
}
