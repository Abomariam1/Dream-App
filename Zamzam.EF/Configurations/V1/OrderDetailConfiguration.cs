using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class OrderDetailConfiguration : IEntityTypeConfiguration<OrderDetail>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<OrderDetail> builder)
    {
        builder.HasKey(x => x.Id);
        //builder.HasKey(x => new { x.OrderId, x.ItemId });

        builder.Property(p => p.Price).HasPrecision(9, 2);
        builder.Property(p => p.Price).HasPrecision(9, 2);
        builder.Property(p => p.Discount).HasPrecision(9, 2);
        builder.Property(p => p.Payed).HasPrecision(9, 2);
        builder.Property(p => p.TotalPrice).HasPrecision(9, 2)
            .HasComputedColumnSql("([Price] * [Quantity])");
        builder.Property(p => p.NetPrice).HasPrecision(9, 2);

        builder.HasOne(p => p.Order)
            .WithMany(p => p.OrderDetails)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Item)
            .WithMany(p => p.OrderDetails)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
