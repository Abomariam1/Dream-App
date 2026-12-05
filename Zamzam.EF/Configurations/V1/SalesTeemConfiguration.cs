using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V1;

public class SalesTeemConfiguration : IEntityTypeConfiguration<SalesTeam>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<SalesTeam> builder)
    {
        builder.HasKey(x => new { x.OrderId, x.EmployeeId });

        builder.HasOne(x => x.Order)
            .WithMany(x => x.SalesTeams)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(x => x.Employee)
            .WithMany(x => x.SalesTeams)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

