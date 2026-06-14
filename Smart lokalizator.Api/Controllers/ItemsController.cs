using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLokalizator.Api.Data;
using SmartLokalizator.Api.Dtos;
using SmartLokalizator.Api.Models;

namespace SmartLokalizator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ItemsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("shelf/{shelfId}")]
    public async Task<ActionResult<List<Item>>> GetItemsForShelf(int shelfId)
    {
        return await _context.Items
            .Where(item => item.ShelfId == shelfId)
            .ToListAsync();
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<ItemSearchResultDto>>> SearchItems([FromQuery] string query)
    {
        return await _context.Items
            .Where(item => item.Name.Contains(query))
            .Select(item => new ItemSearchResultDto
            {
                ItemId = item.Id,
                ItemName = item.Name,

                ShelfId = item.ShelfId,
                ShelfName = item.Shelf!.Name,

                FurnitureId = item.Shelf!.FurnitureId,
                FurnitureName = item.Shelf!.Furniture!.Name,

                RoomId = item.Shelf!.Furniture!.RoomId,
                RoomName = item.Shelf!.Furniture!.Room!.Name
            })
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Item>> CreateItem(Item item)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
        {
            return BadRequest("Nazwa przedmiotu nie może być pusta.");
        }

        _context.Items.Add(item);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetItemsForShelf),
            new { shelfId = item.ShelfId },
            item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateItem(int id, Item updatedItem)
    {
        if (string.IsNullOrWhiteSpace(updatedItem.Name))
        {
            return BadRequest("Nazwa przedmiotu nie może być pusta.");
        }

        var item = await _context.Items.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        item.Name = updatedItem.Name;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _context.Items.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        _context.Items.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}