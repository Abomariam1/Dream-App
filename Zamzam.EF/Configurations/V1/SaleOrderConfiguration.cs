using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1
{
    public class SaleOrderConfiguration : IEntityTypeConfiguration<SaleOrder>, IV1Configuration
    {
        public void Configure(EntityTypeBuilder<SaleOrder> builder)
        {
            builder.HasBaseType<Order>();

            builder.HasOne(s => s.Customer)
                .WithMany(c => c.SaleOrders)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
