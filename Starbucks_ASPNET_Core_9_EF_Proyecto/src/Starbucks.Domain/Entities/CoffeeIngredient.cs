namespace Starbucks.Domain.Entities;

public class CoffeeIngredient
{
    public Guid CoffeeId { get; set; }
    public Coffee? Coffee { get; set; }
    public Guid IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
}
