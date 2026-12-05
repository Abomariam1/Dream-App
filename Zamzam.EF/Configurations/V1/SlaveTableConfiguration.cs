using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dream.EF.Configurations.V1;

public class SlaveTableConfiguration : IEntityTypeConfiguration<SlaveTable>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<SlaveTable> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(100);

        builder.HasOne(x => x.Master)
            .WithMany(m => m.Slaves)
            .HasForeignKey(x => x.MasterId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
