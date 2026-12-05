using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2;

public class ProductInstallmentV2Configuration : IEntityTypeConfiguration<ProductInstallment>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<ProductInstallment> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(x => x.MonthlyInstalment)
            .HasPrecision(9, 2);

        builder.Property(x => x.TotalAmount)
            .HasPrecision(9, 2);

        builder.Property(x => x.PaidAmount)
            .HasPrecision(9, 2);
        //builder.Property(x => x.InstalmentValue)
        //    .HasPrecision(6, 2);
        builder.Property(x => x.IsFinished)
            .HasComputedColumnSql("CASE WHEN [InstalmentsPaid] >= [TotalInstalments] THEN 1 ELSE 0 END");

        builder.HasOne(e => e.CustomerInstallment)
            .WithMany(e => e.ProductInstallments)
            .HasForeignKey(e => e.CustomerInstallmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.OrderDetail)
            .WithMany()
            .HasForeignKey(e => e.OrderDetailId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
