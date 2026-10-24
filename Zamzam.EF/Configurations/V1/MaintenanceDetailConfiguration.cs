using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class MaintenanceDetailConfiguration : IEntityTypeConfiguration<MaintenanceDetail>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<MaintenanceDetail> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Price)
            .HasPrecision(9, 2);

        builder.Property(x => x.Notes)
            .HasMaxLength(150);

        builder.HasOne(x => x.Maintenances)
            .WithMany(x => x.MaintenanceDetails)
            .HasForeignKey(x => x.MaintenanceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Candle)
            .WithMany(x => x.MaintenanceDetails)
            .HasForeignKey(x => x.CandleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Employee)
            .WithMany(x => x.MaintenanceDetails)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}

