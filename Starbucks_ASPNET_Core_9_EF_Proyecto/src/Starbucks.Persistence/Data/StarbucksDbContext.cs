using Microsoft.EntityFrameworkCore;
using Starbucks.Domain.Entities;

namespace Starbucks.Persistence.Data;

public class StarbucksDbContext(DbContextOptions<StarbucksDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Coffee> Coffees => Set<Coffee>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<CoffeeIngredient> CoffeeIngredients => Set<CoffeeIngredient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StarbucksDbContext).Assembly);
    }
}
