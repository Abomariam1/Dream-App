using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class CandleConfiguration : IEntityTypeConfiguration<Candle>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<Candle> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CandleName)
            .HasMaxLength(50);

        builder.Property(p => p.PurchasePrice).HasPrecision(9, 2);
        builder.Property(p => p.SellingPrice).HasPrecision(9, 2);

        builder.Property(x => x.CandelType)
                .HasConversion(x => x.ToString(),
                x => Enum.Parse<CandleType>(x))
                .HasMaxLength(13);

    }
}

