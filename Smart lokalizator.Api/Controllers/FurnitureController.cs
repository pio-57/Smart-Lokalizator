using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLokalizator.Api.Data;
using SmartLokalizator.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace SmartLokalizator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FurnitureController : ControllerBase
{
    private readonly AppDbContext _context;

    public FurnitureController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("room/{roomId}")]
    public async Task<ActionResult<List<Furniture>>> GetFurnitureForRoom(int roomId)
    {
        return await _context.Furniture
            .Where(furniture => furniture.RoomId == roomId)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Furniture>> CreateFurniture(Furniture furniture)
    {
        if (string.IsNullOrWhiteSpace(furniture.Name))
        {
            return BadRequest("Nazwa mebla nie może być pusta.");
        }

        _context.Furniture.Add(furniture);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetFurnitureForRoom),
            new { roomId = furniture.RoomId },
            furniture);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateFurniture(int id, Furniture updatedFurniture)
    {
        if (string.IsNullOrWhiteSpace(updatedFurniture.Name))
        {
            return BadRequest("Nazwa mebla nie może być pusta.");
        }

        var furniture = await _context.Furniture.FindAsync(id);

        if (furniture == null)
        {
            return NotFound();
        }

        furniture.Name = updatedFurniture.Name;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFurniture(int id)
    {
        var furniture = await _context.Furniture.FindAsync(id);

        if (furniture == null)
        {
            return NotFound();
        }

        _context.Furniture.Remove(furniture);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}