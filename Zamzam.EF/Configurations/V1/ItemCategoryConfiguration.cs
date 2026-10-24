using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class ItemCategoryConfiguration : IEntityTypeConfiguration<ItemCategory>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<ItemCategory> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CategoryName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.FilterType)
            .HasConversion(x => x.ToString(),
            x => (FilterType)Enum.Parse(typeof(FilterType), x))
            .HasMaxLength(12);

    }
}

