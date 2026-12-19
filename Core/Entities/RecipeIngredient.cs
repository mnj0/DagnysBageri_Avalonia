namespace Core.Entities;

// Join table, composite key (RecipeId, InventoryId) set in Fluent API
public class RecipeIngredient
{
    public int RecipeId { get; set; }
    public int InventoryId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public Inventory Inventory { get; set; } = null!;
}
