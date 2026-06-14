using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLokalizator.Api.Data;
using SmartLokalizator.Api.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using SmartLokalizator.Api.DTOs;

namespace SmartLokalizator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoomsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Room>>> GetRooms()
    {
        var userId = GetCurrentUserId();

        return await _context.UserRooms
            .Where(userRoom => userRoom.AppUserId == userId)
            .Select(userRoom => new Room
            {
                Id = userRoom.Room.Id,
                Name = userRoom.Room.Name
            })
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Room>> CreateRoom(CreateRoomDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Nazwa pokoju nie może być pusta.");
        }

        var userId = GetCurrentUserId();

        var room = new Room
        {
            Name = dto.Name
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        var userRoom = new UserRoom
        {
            AppUserId = userId,
            RoomId = room.Id
        };

        _context.UserRooms.Add(userRoom);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            room.Id,
            room.Name
        });
    }

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.Parse(userId!);
    }

    [HttpPost("{roomId}/assign-to-me")]
    public async Task<IActionResult> AssignRoomToMe(int roomId)
    {
        var userId = GetCurrentUserId();

        var roomExists = await _context.Rooms.AnyAsync(room => room.Id == roomId);

        if (!roomExists)
        {
            return NotFound("Pokój nie istnieje.");
        }

        var alreadyAssigned = await _context.UserRooms.AnyAsync(userRoom =>
            userRoom.AppUserId == userId && userRoom.RoomId == roomId);

        if (alreadyAssigned)
        {
            return BadRequest("Pokój jest już przypisany do tego użytkownika.");
        }

        var userRoom = new UserRoom
        {
            AppUserId = userId,
            RoomId = roomId
        };

        _context.UserRooms.Add(userRoom);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{roomId}/share")]
    public async Task<IActionResult> ShareRoom(int roomId, ShareRoomDTO dto)
    {
        var currentUserId = GetCurrentUserId();

        var currentUserHasRoom = await _context.UserRooms.AnyAsync(userRoom =>
            userRoom.AppUserId == currentUserId && userRoom.RoomId == roomId);

        if (!currentUserHasRoom)
        {
            return Forbid();
        }

        var targetUser = await _context.AppUsers
            .FirstOrDefaultAsync(user => user.Login == dto.Login);

        if (targetUser == null)
        {
            return NotFound("Nie znaleziono użytkownika.");
        }

        var alreadyShared = await _context.UserRooms.AnyAsync(userRoom =>
            userRoom.AppUserId == targetUser.Id && userRoom.RoomId == roomId);

        if (alreadyShared)
        {
            return BadRequest("Ten użytkownik ma już dostęp do pokoju.");
        }

        var userRoom = new UserRoom
        {
            AppUserId = targetUser.Id,
            RoomId = roomId
        };

        _context.UserRooms.Add(userRoom);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var userId = GetCurrentUserId();

        var hasAccess = await _context.UserRooms.AnyAsync(userRoom =>
            userRoom.AppUserId == userId && userRoom.RoomId == id);

        if (!hasAccess)
        {
            return Forbid();
        }

        var room = await _context.Rooms
            .Include(room => room.UserRooms)
            .Include(room => room.Furniture)
                .ThenInclude(furniture => furniture.Shelves)
                    .ThenInclude(shelf => shelf.Items)
            .FirstOrDefaultAsync(room => room.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}