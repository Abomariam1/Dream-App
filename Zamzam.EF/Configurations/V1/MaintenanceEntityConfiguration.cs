using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class MaintenanceEntityConfiguration : IEntityTypeConfiguration<Maintenance>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<Maintenance> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.OrderDetails)
            .WithMany(x => x.Maintenances)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Item)
            .WithMany(x => x.Maintenances)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Customer)
             .WithMany(x => x.Maintenances)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);
    }
}
