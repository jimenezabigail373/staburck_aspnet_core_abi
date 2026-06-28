namespace Starbucks.Application.Dtos;

public record CoffeeResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    string? ImageUrl,
    int CategoryId,
    string? CategoryName);

public record CreateCoffeeRequest(
    string Name,
    string? Description,
    decimal Price,
    string? ImageUrl,
    int CategoryId);

public record UpdateCoffeeRequest(
    string Name,
    string? Description,
    decimal Price,
    string? ImageUrl,
    int CategoryId);
