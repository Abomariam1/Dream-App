using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class ProductInstallmentConfiguration : IEntityTypeConfiguration<ProductInstallment>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<ProductInstallment> builder)
    {
        builder.Property(x => x.Balance)
            .HasPrecision(6, 2);

        builder.Property(x => x.InstalmentValue).HasPrecision(9, 2);

        builder.HasOne(x => x.CustomerInstallment)
            .WithMany(x => x.ProductInstallments)
            .HasForeignKey(x => x.CustomerInstallmentId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}

