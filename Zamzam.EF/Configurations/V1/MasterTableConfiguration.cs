using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class MasterTableConfiguration : IEntityTypeConfiguration<MasterTable>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<MasterTable> builder)
    {
        builder.HasKey(x => x.EntityId);
        builder.Property(x => x.Name)
            .HasMaxLength(100);
    }
}
