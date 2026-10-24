using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(k => k.Id);
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(p => p.Address)
            .HasMaxLength(100);
        builder.Property(p => p.Phone)
            .HasMaxLength(15);

        builder.Property(t => t.Balance)
            .HasPrecision(9, 2);
    }
}
