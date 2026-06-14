using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLokalizator.Api.Data;
using SmartLokalizator.Api.Models;

namespace SmartLokalizator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ShelvesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ShelvesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("furniture/{furnitureId}")]
    public async Task<ActionResult<List<Shelf>>> GetShelvesForFurniture(int furnitureId)
    {
        return await _context.Shelves
            .Where(shelf => shelf.FurnitureId == furnitureId)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Shelf>> CreateShelf(Shelf shelf)
    {
        if (string.IsNullOrWhiteSpace(shelf.Name))
        {
            return BadRequest("Nazwa półki nie może być pusta.");
        }

        _context.Shelves.Add(shelf);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetShelvesForFurniture),
            new { furnitureId = shelf.FurnitureId },
            shelf);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateShelf(int id, Shelf updatedShelf)
    {
        if (string.IsNullOrWhiteSpace(updatedShelf.Name))
        {
            return BadRequest("Nazwa półki nie może być pusta.");
        }

        var shelf = await _context.Shelves.FindAsync(id);

        if (shelf == null)
        {
            return NotFound();
        }

        shelf.Name = updatedShelf.Name;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShelf(int id)
    {
        var shelf = await _context.Shelves.FindAsync(id);

        if (shelf == null)
        {
            return NotFound();
        }

        _context.Shelves.Remove(shelf);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}