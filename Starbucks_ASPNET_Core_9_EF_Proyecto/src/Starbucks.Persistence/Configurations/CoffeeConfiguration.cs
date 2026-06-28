using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Starbucks.Domain.Entities;

namespace Starbucks.Persistence.Configurations;

public class CoffeeConfiguration : IEntityTypeConfiguration<Coffee>
{
    public void Configure(EntityTypeBuilder<Coffee> builder)
    {
        builder.Property(coffee => coffee.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(coffee => coffee.Description)
            .HasMaxLength(500);

        builder.Property(coffee => coffee.Price)
            .HasPrecision(10, 2);

        builder.Property(coffee => coffee.ImageUrl)
            .HasMaxLength(300);

        builder.HasOne(coffee => coffee.Category)
            .WithMany(category => category.Coffees)
            .HasForeignKey(coffee => coffee.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
