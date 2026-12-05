using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.EF.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dream.EF.Configurations.V1;

public class CustomerMaintenanceConfiguration : IEntityTypeConfiguration<CustomerMaintenance>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<CustomerMaintenance> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CandelType)
            .HasConversion(x => x.ToString(),
            x => Enum.Parse<CandleType>(x))
            .HasMaxLength(13);

        builder.HasOne(x => x.Maintenance)
            .WithMany(x => x.CustomerMaintenances)
            .HasForeignKey(x => x.MaintenanceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

