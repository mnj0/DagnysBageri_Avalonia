using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");

        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.SupplierName).HasColumnName("suppliername").HasMaxLength(80).IsUnicode(false).IsRequired();
        builder.Property(s => s.ContactPerson).HasColumnName("contactperson").HasMaxLength(60).IsUnicode(false).IsRequired();
        builder.Property(s => s.Phone).HasColumnName("phone").HasMaxLength(15).IsUnicode(false).IsRequired();
        builder.Property(s => s.Email).HasColumnName("email").HasMaxLength(128).IsUnicode(false).IsRequired();

        // deleting a supplier keeps its products and sets products.supplier_id to null
        builder.HasMany(s => s.Products)
            .WithOne(p => p.Supplier)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
