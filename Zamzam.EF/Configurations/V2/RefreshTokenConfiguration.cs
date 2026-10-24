using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(n => n.UserId).IsRequired()
            .HasMaxLength(36);

        builder.Property(n => n.Token).IsRequired()
            .HasMaxLength(200);

        builder.Property(n => n.JwtId).IsRequired()
            .HasMaxLength(200);

        builder.Property(n => n.NewToken).IsRequired()
            .HasMaxLength(200);
    }
}
