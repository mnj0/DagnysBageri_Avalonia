namespace Core.Entities;

// Join table, composite key (RecipeId, ProductId) set in Fluent API
public class RecipeIngredient
{
    public int RecipeId { get; set; }
    public int ProductId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
