using Starbucks.Application.Dtos;

namespace Starbucks.Application.Interfaces;

public interface ICoffeeService
{
    Task<IReadOnlyList<CoffeeResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<CoffeeResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<CoffeeResponse> CreateAsync(CreateCoffeeRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid id, UpdateCoffeeRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
