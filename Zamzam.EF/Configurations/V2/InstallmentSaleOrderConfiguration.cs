using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2;

public class InstallmentSaleOrderConfiguration : IEntityTypeConfiguration<InstallmentedSaleOrder>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<InstallmentedSaleOrder> builder)
    {

        builder.HasBaseType<SaleOrder>();

        builder.Property(i => i.InstallmentValue)
            .HasPrecision(9, 2);

        builder.HasOne<SaleOrder>()
            .WithOne()
            .HasForeignKey<SaleOrder>()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
