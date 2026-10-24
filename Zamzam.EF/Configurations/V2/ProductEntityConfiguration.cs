using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2
{
    public class ProductEntityConfiguration : IEntityTypeConfiguration<Product>, IV2Configuration
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(n => n.Name).IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.PurchasingPrice)
                .HasDefaultValue(0)
                .HasPrecision(9, 2);

            builder.Property(s => s.SellingCashPrice)
                .HasDefaultValue(0)
                .HasPrecision(9, 2);

            builder.Property(s => s.InslallmentValue)
                .HasDefaultValue(0)
                .HasPrecision(9, 2);

            builder.Property(i => i.InstallmentPrice)
                .HasDefaultValue(0)
                .HasPrecision(9, 2);

            builder.Property(b => b.Balance)
                .HasDefaultValue(0);

            builder.HasOne(x => x.ProductCategory)
                .WithMany(x => x.Items)
                .HasPrincipalKey(x => x.Id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}