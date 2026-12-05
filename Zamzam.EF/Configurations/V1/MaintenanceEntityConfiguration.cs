using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dream.EF.Configurations.V1;

public class MaintenanceEntityConfiguration : IEntityTypeConfiguration<Maintenance>, IV1Configuration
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
