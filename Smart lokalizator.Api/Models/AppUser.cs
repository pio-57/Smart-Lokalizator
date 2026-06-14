namespace SmartLokalizator.Api.Models;

public class AppUser
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = "";

    public List<UserRoom> UserRooms { get; set; } = new();
}