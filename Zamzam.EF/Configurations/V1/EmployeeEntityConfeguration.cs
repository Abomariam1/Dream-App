using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class EmployeeEntityConfeguration : IEntityTypeConfiguration<Employee>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {

        builder.HasKey(x => x.Id);

        builder.Property(n => n.Name).IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Phone1).HasMaxLength(15);
        builder.Property(p => p.Phone2).HasMaxLength(15);

        builder.Property(a => a.Address1).HasMaxLength(150);
        builder.Property(a => a.Address2).HasMaxLength(150);

        builder.Property(a => a.Qualification).HasMaxLength(100);
        builder.Property(a => a.JobTitel).HasMaxLength(30);
        builder.Property(a => a.Salary).HasPrecision(9, 2);

        builder.HasOne(x => x.Department)
            .WithMany(x => x.Employees)
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Village)
            .WithMany(x => x.Employees)
            .HasForeignKey(x => x.VillageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

