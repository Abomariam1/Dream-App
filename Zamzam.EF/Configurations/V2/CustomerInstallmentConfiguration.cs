using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class CustomerInstallmentConfiguration : IEntityTypeConfiguration<CustomerInstallment>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<CustomerInstallment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Balance)
            .HasPrecision(9, 2);

        builder.HasOne(x => x.Customer)
            .WithOne()
            .HasForeignKey<CustomerInstallment>(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        ;
    }
}

