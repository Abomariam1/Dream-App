using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V1;

public class InstallmentSaleOrderConfiguration : IEntityTypeConfiguration<InstallmentedSaleOrder>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<InstallmentedSaleOrder> builder)
    {

        builder.HasBaseType<SaleOrder>();

        builder.Property(i => i.InstallmentValue)
            .HasPrecision(9, 2);
    }
}
