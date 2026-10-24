using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.Domain.V2.Types;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class OrderConfiguration : IEntityTypeConfiguration<Order>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {

        builder.HasKey(x => x.Id);
        builder.UseTptMappingStrategy();
        builder.Property(x => x.InvoiceType)
            .HasConversion(x => x.ToString(),
            x => Enum.Parse<InvoiceType>(x))
            .HasMaxLength(20);

        builder.Property(x => x.OrderType)
            .HasConversion(x => x.ToString(),
            x => Enum.Parse<OrderType>(x))
            .HasMaxLength(20);

        builder.HasOne(x => x.Employee)
             .WithMany(c => c.Orders)
             .HasForeignKey(x => x.EmployeeId)
             .OnDelete(DeleteBehavior.Restrict);


        builder.Property(d => d.OrderDate)
            .HasDefaultValueSql("GETDATE()");

        builder.Property(t => t.TotalPrice)
            .HasPrecision(9, 2);

        builder.Property(t => t.TotalDiscount)
            .HasPrecision(9, 2);

        builder.Property(t => t.TaxAmount)
            .HasPrecision(9, 2);

        builder.Property(t => t.TaxPercent)
            .HasPrecision(5, 2);

        builder.Property(t => t.TotalPayed)
            .HasPrecision(9, 2);
        builder.Property(s => s.NetPrice)
            .HasPrecision(9, 2)
            .HasComputedColumnSql("[TotalPrice] - [TotalDiscount] + [TaxAmount]");

        builder.Property(b => b.Currency)
            .HasMaxLength(3)
            .IsUnicode(false);

        builder.Property(b => b.ReferenceNumber)
            .HasMaxLength(50);
        builder.Property(b => b.Notes)
            .HasMaxLength(400);

    }
}
