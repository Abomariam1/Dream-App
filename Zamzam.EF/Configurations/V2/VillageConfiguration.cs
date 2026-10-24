using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class VillageConfiguration : IEntityTypeConfiguration<Village>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<Village> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(v => v.ArabicName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(v => v.EnglishName)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(x => x.Location)
            .HasMaxLength(250)
            .IsRequired(false);

        builder.Property(v => v.Area)
            .HasPrecision(9, 2);


        builder.HasOne(x => x.City)
            .WithMany(x => x.Villages)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

