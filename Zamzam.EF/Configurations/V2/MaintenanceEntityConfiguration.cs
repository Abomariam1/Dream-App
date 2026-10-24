using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class MaintenanceEntityConfiguration : IEntityTypeConfiguration<Maintenance>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<Maintenance> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.OrderDetails)
            .WithMany(x => x.Maintenances)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.Maintenances)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Customer)
             .WithMany(x => x.Maintenances)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);
    }
}
