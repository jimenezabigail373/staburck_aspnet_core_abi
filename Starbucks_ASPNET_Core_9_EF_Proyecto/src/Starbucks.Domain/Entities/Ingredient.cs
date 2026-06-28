namespace Starbucks.Domain.Entities;

public class Ingredient : BaseEntity
{
    public required string Name { get; set; }
    public ICollection<CoffeeIngredient> CoffeeIngredients { get; set; } = [];
}
