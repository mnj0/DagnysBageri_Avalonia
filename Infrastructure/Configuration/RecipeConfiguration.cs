using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("recipes");

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.RecipeName).HasColumnName("recipename").HasMaxLength(30).IsUnicode(false).IsRequired();
    }
}
