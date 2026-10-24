using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class CollectorVillageConfiguration : IEntityTypeConfiguration<CollectorVillage>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<CollectorVillage> builder)
    {
        //builder.Property(x => x.CustomerInstallmentId)
        //    .UseIdentityColumn()
        //    .ValueGeneratedOnAdd();
        builder.Ignore(x => x.Id);

        builder.HasKey(x => new { x.VillageId, x.CollectorId });

        builder.HasOne(x => x.Employee)
            .WithMany(x => x.CollectorVillages)
            .HasForeignKey(x => x.CollectorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Village)
            .WithMany(x => x.CollectorVillages)
            .HasForeignKey(x => x.VillageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

