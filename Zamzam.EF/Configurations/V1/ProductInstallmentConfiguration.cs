using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dream.EF.Configurations.V1;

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

        builder.HasOne(x => x.Product)
            .WithMany(x => x.ProductInstallments)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.InstallmentedSaleOrder)
            .WithMany(x => x.ProductInstallments)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}

