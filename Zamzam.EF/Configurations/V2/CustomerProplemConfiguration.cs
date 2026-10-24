using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.Domain.V2.Types;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class CustomerProplemConfiguration : IEntityTypeConfiguration<CustomerProplem>, IV2Configuration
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

