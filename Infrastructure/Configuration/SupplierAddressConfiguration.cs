using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierAddressConfiguration : IEntityTypeConfiguration<SupplierAddress>
{
    public void Configure(EntityTypeBuilder<SupplierAddress> builder)
    {
        builder.ToTable("supplieraddresses");

        builder.Property(sa => sa.AddressId).HasColumnName("address_id");
        builder.Property(sa => sa.SupplierId).HasColumnName("supplier_id");
        builder.Property(sa => sa.AddressTypeId).HasColumnName("addresstype_id");

        builder.HasKey(sa => new { sa.AddressId, sa.SupplierId, sa.AddressTypeId });

        builder.HasOne(sa => sa.Address)
            .WithMany(a => a.SupplierAddresses)
            .HasForeignKey(sa => sa.AddressId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sa => sa.Supplier)
            .WithMany(s => s.SupplierAddresses)
            .HasForeignKey(sa => sa.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sa => sa.AddressType)
            .WithMany(t => t.SupplierAddresses)
            .HasForeignKey(sa => sa.AddressTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
