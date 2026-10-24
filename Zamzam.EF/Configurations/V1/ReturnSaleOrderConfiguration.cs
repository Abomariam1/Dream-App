using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class ReturnSaleOrderConfiguration : IEntityTypeConfiguration<ReturnSaleOrder>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<ReturnSaleOrder> builder)
    {
        builder.HasOne(x => x.Customer)
            .WithMany(x => x.ReturnSales)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);



        builder.HasIndex(x => x.ContractId);

        builder.Property(p => p.TotalDiscount).HasPrecision(9, 2);
        builder.Property(p => p.TotalPrice).HasPrecision(9, 2);
        builder.Property(p => p.TotalPayed).HasPrecision(9, 2);
        builder.Property(p => p.TotalRemaining).HasPrecision(9, 2);

    }
}
