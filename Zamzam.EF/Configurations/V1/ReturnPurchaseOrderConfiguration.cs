using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class ReturnPurchaseOrderConfiguration : IEntityTypeConfiguration<ReturnPurchaseOrder>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<ReturnPurchaseOrder> builder)
    {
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


    }
}
