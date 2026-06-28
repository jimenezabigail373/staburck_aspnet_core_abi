using Microsoft.EntityFrameworkCore;
using Starbucks.Application.Dtos;
using Starbucks.Application.Interfaces;
using Starbucks.Domain.Entities;
using Starbucks.Persistence.Data;

namespace Starbucks.Application.Services;

public class CoffeeService(StarbucksDbContext context) : ICoffeeService
{
    public async Task<IReadOnlyList<CoffeeResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Coffees
            .AsNoTracking()
            .Include(coffee => coffee.Category)
            .OrderBy(coffee => coffee.Name)
            .Select(coffee => ToResponse(coffee))
            .ToListAsync(cancellationToken);
    }

    public async Task<CoffeeResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await context.Coffees
            .AsNoTracking()
            .Include(coffee => coffee.Category)
            .Where(coffee => coffee.Id == id)
            .Select(coffee => ToResponse(coffee))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CoffeeResponse> CreateAsync(CreateCoffeeRequest request, CancellationToken cancellationToken)
    {
        var coffee = new Coffee
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId
        };

        context.Coffees.Add(coffee);
        await context.SaveChangesAsync(cancellationToken);

        await context.Entry(coffee).Reference(item => item.Category).LoadAsync(cancellationToken);
        return ToResponse(coffee);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateCoffeeRequest request, CancellationToken cancellationToken)
    {
        var coffee = await context.Coffees.FindAsync([id], cancellationToken);
        if (coffee is null)
        {
            return false;
        }

        coffee.Name = request.Name;
        coffee.Description = request.Description;
        coffee.Price = request.Price;
        coffee.ImageUrl = request.ImageUrl;
        coffee.CategoryId = request.CategoryId;

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var coffee = await context.Coffees.FindAsync([id], cancellationToken);
        if (coffee is null)
        {
            return false;
        }

        context.Coffees.Remove(coffee);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static CoffeeResponse ToResponse(Coffee coffee)
    {
        return new CoffeeResponse(
            coffee.Id,
            coffee.Name,
            coffee.Description,
            coffee.Price,
            coffee.ImageUrl,
            coffee.CategoryId,
            coffee.Category?.Name);
    }
}
