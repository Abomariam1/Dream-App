using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2
{
    public class SaleOrderConfiguration : IEntityTypeConfiguration<SaleOrder>, IV2Configuration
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
