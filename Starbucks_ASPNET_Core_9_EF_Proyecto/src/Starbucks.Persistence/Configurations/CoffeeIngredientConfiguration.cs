using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Starbucks.Domain.Entities;

namespace Starbucks.Persistence.Configurations;

public class CoffeeIngredientConfiguration : IEntityTypeConfiguration<CoffeeIngredient>
{
    public void Configure(EntityTypeBuilder<CoffeeIngredient> builder)
    {
        builder.HasKey(item => new { item.CoffeeId, item.IngredientId });

        builder.HasOne(item => item.Coffee)
            .WithMany(coffee => coffee.CoffeeIngredients)
            .HasForeignKey(item => item.CoffeeId);

        builder.HasOne(item => item.Ingredient)
            .WithMany(ingredient => ingredient.CoffeeIngredients)
            .HasForeignKey(item => item.IngredientId);
    }
}
