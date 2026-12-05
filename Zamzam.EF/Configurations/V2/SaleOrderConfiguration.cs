using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2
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
