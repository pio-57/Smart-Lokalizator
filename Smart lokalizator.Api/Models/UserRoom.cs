namespace SmartLokalizator.Api.Models;

public class UserRoom
{
    public int AppUserId { get; set; }
    public AppUser? AppUser { get; set; } = null!;

    public int RoomId { get; set; }
    public Room? Room { get; set; } = null!;
}