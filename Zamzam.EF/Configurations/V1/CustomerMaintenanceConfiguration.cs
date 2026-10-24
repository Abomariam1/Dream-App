using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class CustomerMaintenanceConfiguration : IEntityTypeConfiguration<CustomerMaintenance>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<CustomerMaintenance> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CandelType)
            .HasConversion(x => x.ToString(),
            x => (CandleType)Enum.Parse(typeof(CandleType), x))
            .HasMaxLength(13);

        builder.HasOne(x => x.Maintenance)
            .WithMany(x => x.CustomerMaintenances)
            .HasForeignKey(x => x.MaintenanceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

