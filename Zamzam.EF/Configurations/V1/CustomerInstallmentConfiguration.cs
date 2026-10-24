using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class CustomerInstallmentConfiguration : IEntityTypeConfiguration<CustomerInstallment>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<CustomerInstallment> builder)
    {
        builder.Property(x => x.Balance)
            .HasPrecision(9, 2);
        builder.Property(x => x.InstalmentValue)
            .HasPrecision(6, 2);
        //builder.Property(x => x.OrderID)
        //    .IsRequired(false);
        builder.HasOne(x => x.Customer)
            .WithOne();

    }
}

