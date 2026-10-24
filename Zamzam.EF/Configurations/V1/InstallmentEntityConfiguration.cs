using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class InstallmentEntityConfiguration : IEntityTypeConfiguration<Installment>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<Installment> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(p => p.Value)
            .HasPrecision(9, 2);

        builder.Property(d => d.PayedOn)
            .HasDefaultValueSql("GETDATE()");

        builder.HasOne(s => s.CustomerInstallment)
            .WithMany(p => p.Installments)
            .HasForeignKey(i => i.CustomerInstallmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Employee)
            .WithMany(p => p.Installments)
            .HasForeignKey(i => i.EmployeeId);

        builder.HasOne(p => p.ProductInstallment)
            .WithMany(p => p.Installments)
            .HasForeignKey(i => i.ProductInstallmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
