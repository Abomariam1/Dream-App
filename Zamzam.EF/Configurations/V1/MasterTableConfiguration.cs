using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dream.EF.Configurations.V1;

public class MasterTableConfiguration : IEntityTypeConfiguration<MasterTable>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<MasterTable> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(100);
    }
}
