using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V1;

public class SupplierOperationConfiguration : IEntityTypeConfiguration<SupplierOperations>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<SupplierOperations> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(a => a.Supplier)
            .WithMany(a => a.SupplierOperations)
            .HasForeignKey(a => a.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Order)
            .WithMany(a => a.SupplierOperations)
            .HasForeignKey(a => a.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.OperationType)
            .HasConversion(
            x => x.ToString(),
            x => (OperationType)Enum.Parse(typeof(OperationType), x))
            .HasMaxLength(7);

        builder.Property(t => t.OldBalance)
            .HasPrecision(9, 2);

        builder.Property(t => t.NewBalance)
            .HasPrecision(9, 2);

        builder.Property(t => t.Value)
            .HasPrecision(9, 2);


    }
}
