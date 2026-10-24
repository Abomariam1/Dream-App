using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.Domain.V2.Types;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CategoryName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.FilterType)
            .HasConversion(x => x.ToString(),
            x => Enum.Parse<FilterType>(x))
            .HasMaxLength(12);

    }
}

