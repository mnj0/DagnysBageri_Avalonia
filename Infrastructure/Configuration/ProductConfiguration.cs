using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.ItemNumber).HasColumnName("itemnumber").HasMaxLength(15).IsUnicode(false).IsRequired();
        builder.HasIndex(p => p.ItemNumber).IsUnique();
        builder.Property(p => p.ItemName).HasColumnName("itemname").HasMaxLength(80).IsUnicode(false).IsRequired();
        builder.Property(p => p.PricePerKg).HasColumnName("pricepergkg").HasPrecision(18, 2).IsRequired();
        builder.Property(p => p.SupplierId).HasColumnName("supplier_id");

        builder.ToTable(t => t.HasCheckConstraint("CK_Product_PricePerKg_NonNegative", "pricepergkg >= 0"));
    }
}
