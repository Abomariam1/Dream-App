using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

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
