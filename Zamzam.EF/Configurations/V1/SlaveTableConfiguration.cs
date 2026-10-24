using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class SlaveTableConfiguration : IEntityTypeConfiguration<SlaveTable>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<SlaveTable> builder)
    {
        builder.HasKey(x => x.EntityId);

        builder.Property(x => x.Name)
            .HasMaxLength(100);

        builder.HasOne(x => x.Master)
            .WithMany(m => m.Slaves)
            .HasForeignKey(x => x.MasterId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
