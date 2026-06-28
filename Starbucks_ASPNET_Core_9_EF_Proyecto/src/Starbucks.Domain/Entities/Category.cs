namespace Starbucks.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public ICollection<Coffee> Coffees { get; set; } = [];
}
