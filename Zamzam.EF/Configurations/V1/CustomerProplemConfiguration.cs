using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V1;

public class CustomerProplemConfiguration : IEntityTypeConfiguration<CustomerProplem>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<CustomerProplem> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
            .HasMaxLength(250);

        builder.Property(x => x.ProplemType)
            .HasConversion(x => x.ToString(),
            x => (ProplemType)Enum.Parse(typeof(ProplemType), x))
            .HasMaxLength(11);

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Proplems)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}

