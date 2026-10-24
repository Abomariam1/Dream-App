using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class CollectorVillageConfiguration : IEntityTypeConfiguration<CollectorVillage>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<CollectorVillage> builder)
    {
        //builder.Property(x => x.CustomerInstallmentId)
        //    .UseIdentityColumn()
        //    .ValueGeneratedOnAdd();
        builder.HasKey(x => x.Id);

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

