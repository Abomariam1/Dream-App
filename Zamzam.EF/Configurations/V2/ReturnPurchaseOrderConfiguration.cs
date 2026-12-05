using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2;

public class ReturnPurchaseOrderConfiguration : IEntityTypeConfiguration<ReturnPurchaseOrder>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<ReturnPurchaseOrder> builder)
    {
        builder.HasBaseType<Order>();

        builder.HasOne(x => x.Purchase)
            .WithMany(x => x.ReturnPurchaseOrders)
            .HasForeignKey(x => x.PurchaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Supplier)
            .WithMany(x => x.ReturnPurchaseOrders)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.TotalPrice).HasPrecision(9, 2);
        builder.Property(p => p.TotalDiscount).HasPrecision(9, 2);
        builder.Property(p => p.TotalPayed).HasPrecision(9, 2);
        builder.Property(p => p.TotalRemaining).HasPrecision(9, 2);
        builder.Property(p => p.ReasonForReturn).HasMaxLength(250);

    }
}
