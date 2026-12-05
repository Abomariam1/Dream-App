using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dream.EF.Configurations.V1;

public class CollectorVillageConfiguration : IEntityTypeConfiguration<CollectorVillage>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<CollectorVillage> builder)
    {
        //builder.Property(x => x.ProductInstallmentId)
        //    .UseIdentityColumn()
        //    .ValueGeneratedOnAdd();
        builder.Ignore(x => x.Id);
        builder.HasKey(x => new { x.CollectorId, x.VillageId });

        builder.HasOne(x => x.Village)
            .WithMany(x => x.CollectorVillages)
            .HasForeignKey(x => x.VillageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Employee)
            .WithMany(x => x.CollectorVillages)
            .HasForeignKey(x => x.CollectorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

