using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Starbucks.Domain.Entities;

namespace Starbucks.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(category => category.Name)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(category => category.Description)
            .HasMaxLength(250);

        builder.HasData(
            new Category { Id = 1, Name = "Hot Coffees", Description = "Bebidas calientes a base de cafe." },
            new Category { Id = 2, Name = "Cold Coffees", Description = "Opciones frias y refrescantes." }
        );
    }
}
