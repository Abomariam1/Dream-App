using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class ReturnSaleOrderConfiguration : IEntityTypeConfiguration<ReturnSaleOrder>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<ReturnSaleOrder> builder)
    {
        builder.HasBaseType<Order>();

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.ReturnSales)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SaleOrder)
            .WithMany(x => x.ReturnSaleOrders)
            .HasForeignKey(x => x.ContractId)
            .OnDelete(DeleteBehavior.Restrict);



        builder.HasIndex(x => x.ContractId);

        builder.Property(p => p.TotalDiscount).HasPrecision(9, 2);
        builder.Property(p => p.TotalPrice).HasPrecision(9, 2);
        builder.Property(p => p.TotalPayed).HasPrecision(9, 2);
        builder.Property(p => p.TotalRemaining).HasPrecision(9, 2);
        builder.Property(p => p.ReasonForReturn).HasMaxLength(450);

    }
}
