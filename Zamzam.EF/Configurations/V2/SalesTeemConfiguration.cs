using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2;

public class SalesTeemConfiguration : IEntityTypeConfiguration<SalesTeam>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<SalesTeam> builder)
    {
        builder.HasKey(x => new { x.OrderId, x.EmployeeId });

        builder.HasOne(x => x.SaleOrder)
            .WithMany(x => x.SalesTeams)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(x => x.Employee)
            .WithMany(x => x.SalesTeams)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

