using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class CustomerEntityConfiguration : IEntityTypeConfiguration<Customer>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(a => a.Village)
            .WithMany(a => a.Customers)
            .HasForeignKey(a => a.VillageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(n => n.Name).IsRequired()
            .HasMaxLength(100);
        builder.Property(p => p.Phone1).HasMaxLength(15);
        builder.Property(p => p.Phone2).HasMaxLength(15);
        builder.Property(a => a.Address1).HasMaxLength(150);
        builder.Property(a => a.Address2).HasMaxLength(150);
        builder.Property(n => n.Notes).HasMaxLength(150);

    }
}