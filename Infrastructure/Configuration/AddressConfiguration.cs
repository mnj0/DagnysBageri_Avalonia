using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("addresses");

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.AddressLine).HasColumnName("addressline").HasMaxLength(60).IsUnicode(false).IsRequired();
        builder.Property(a => a.PostCode).HasColumnName("postcode").HasMaxLength(5).IsFixedLength().IsUnicode(false).IsRequired();
        builder.Property(a => a.City).HasColumnName("city").HasMaxLength(60).IsUnicode(false).IsRequired();
    }
}
