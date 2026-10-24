using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class FilterCandleConfiguration : IEntityTypeConfiguration<FilterCandle>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<FilterCandle> builder)
    {
        builder.Ignore(x => x.Id);

        builder.HasKey(x => new { x.CandleId, x.FilterId });

        builder.Property(x => x.FilterType)
            .HasConversion(x => x.ToString(),
            x => (FilterType)Enum.Parse(typeof(FilterType), x))
            .HasMaxLength(12);

        builder.HasOne(x => x.Filter)
            .WithMany(x => x.FilterCandels)
            .HasForeignKey(x => x.FilterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Candle)
            .WithMany(x => x.FilterCandels)
            .HasForeignKey(x => x.CandleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

