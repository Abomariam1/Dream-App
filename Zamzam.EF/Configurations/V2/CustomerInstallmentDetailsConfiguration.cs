using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2;

public class CustomerInstallmentDetailsConfiguration : IEntityTypeConfiguration<CustomerInstallmentDetails>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<CustomerInstallmentDetails> builder)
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

        builder.HasOne(e => e.CustomerInstallment)
            .WithMany(e => e.CustomerInstallmentDetails)
            .HasForeignKey(e => e.CustomerInstallmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.OrderDetail)
            .WithMany()
            .HasForeignKey(e => e.OrderDetailId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
