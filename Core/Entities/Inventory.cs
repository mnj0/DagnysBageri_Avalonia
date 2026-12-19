namespace Core.Entities;

public class Inventory : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public List<RecipeIngredient> RecipeIngredients { get; set; } = [];
}
