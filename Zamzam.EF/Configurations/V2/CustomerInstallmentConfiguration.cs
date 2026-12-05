using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2;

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

