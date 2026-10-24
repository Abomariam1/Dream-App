using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class DepartmentEntityConfiguration : IEntityTypeConfiguration<Department>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {

        builder.HasKey(x => x.Id);

        builder.Property(n => n.DepName).IsRequired()
            .HasMaxLength(30);
    }
}
