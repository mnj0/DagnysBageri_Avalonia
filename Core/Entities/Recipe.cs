namespace Core.Entities;

public class Recipe : BaseEntity
{
    public required string RecipeName { get; set; }
    public List<RecipeIngredient> RecipeIngredients { get; set; } = [];
}
