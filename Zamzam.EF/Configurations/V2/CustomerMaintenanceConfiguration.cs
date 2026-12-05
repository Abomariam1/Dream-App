using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.Domain.V2.Types;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2;

public class CustomerMaintenanceConfiguration : IEntityTypeConfiguration<CustomerMaintenance>, IV2Configuration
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

