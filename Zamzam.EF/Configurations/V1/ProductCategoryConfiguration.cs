using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.EF.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dream.EF.Configurations.V1;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>, IV1Configuration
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

