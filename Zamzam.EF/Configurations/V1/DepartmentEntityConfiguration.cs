using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V1;

public class DepartmentEntityConfiguration : IEntityTypeConfiguration<Department>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {

        builder.HasKey(x => x.Id);

        builder.Property(n => n.DepName).IsRequired()
            .HasMaxLength(30);
    }
}
