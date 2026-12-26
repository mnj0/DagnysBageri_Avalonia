using Core.Entities;

namespace Core.Specifications;

public class ProductSpecification : BaseSpecification<Product>
{
    public ProductSpecification(string search)
        : base(p => p.ItemName.ToLower().Contains(search.ToLower()))
    {
        AddInclude(p => p.Supplier!);
        AddInclude(p => p.RecipeIngredients);
        AddOrderByAscending(p => p.ItemName);
    }
}