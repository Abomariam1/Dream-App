using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2;

public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.HasBaseType<Order>();

        builder.Property(x => x.InvoiceNumber)
            .IsRequired();

        builder.HasIndex(x => x.InvoiceNumber)
            .IsUnique();

        builder.HasOne(x => x.Supplier)
            .WithMany(x => x.PurchaseOrders)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.ReturnPurchaseOrders)
            .WithOne(x => x.Purchase)
            .HasForeignKey(x => x.PurchaseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
