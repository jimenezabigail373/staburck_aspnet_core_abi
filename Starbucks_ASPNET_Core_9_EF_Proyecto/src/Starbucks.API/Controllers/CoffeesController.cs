using Microsoft.AspNetCore.Mvc;
using Starbucks.Application.Dtos;
using Starbucks.Application.Interfaces;

namespace Starbucks.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoffeesController(ICoffeeService coffeeService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CoffeeResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var coffees = await coffeeService.GetAllAsync(cancellationToken);
        return Ok(coffees);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CoffeeResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var coffee = await coffeeService.GetByIdAsync(id, cancellationToken);
        return coffee is null ? NotFound() : Ok(coffee);
    }

    [HttpPost]
    public async Task<ActionResult<CoffeeResponse>> Create(CreateCoffeeRequest request, CancellationToken cancellationToken)
    {
        var coffee = await coffeeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = coffee.Id }, coffee);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateCoffeeRequest request, CancellationToken cancellationToken)
    {
        var updated = await coffeeService.UpdateAsync(id, request, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await coffeeService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
