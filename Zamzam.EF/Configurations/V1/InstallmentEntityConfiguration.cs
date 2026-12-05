using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dream.EF.Configurations.V1;

public class InstallmentEntityConfiguration : IEntityTypeConfiguration<Installment>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<Installment> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(p => p.Value)
            .HasPrecision(9, 2);

        builder.Property(d => d.PayedOn)
            .HasDefaultValueSql("GETDATE()");

        builder.HasOne(e => e.Employee)
            .WithMany(p => p.Installments)
            .HasForeignKey(i => i.EmployeeId);

        builder.HasOne(p => p.ProductInstallment)
            .WithMany(p => p.Installments)
            .HasForeignKey(i => i.ProductInstallmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
