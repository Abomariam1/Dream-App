using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dream.Domain.V2.Entites;
using Dream.Domain.V2.Types;
using Dream.EF.Configurations.Common;

namespace Dream.EF.Configurations.V2;

public class CandleConfiguration : IEntityTypeConfiguration<Candle>, IV2Configuration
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

