using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class InstallmentEntityConfiguration : IEntityTypeConfiguration<Installment>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<Installment> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(p => p.Value)
            .HasPrecision(9, 2);

        builder.Property(d => d.PayedOn)
            .HasDefaultValueSql("GETDATE()");

        builder.Property(n => n.Notes)
            .HasMaxLength(500);

        builder.HasOne(s => s.CustomerInstallmentDetails)
            .WithMany(d => d.Installments)
            .HasForeignKey(x => x.CustomerInstallmentDetailsId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Employee)
            .WithMany(p => p.Installments)
            .HasForeignKey(i => i.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
