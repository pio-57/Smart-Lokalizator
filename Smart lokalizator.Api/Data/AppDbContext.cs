using Microsoft.EntityFrameworkCore;
using SmartLokalizator.Api.Models;

namespace SmartLokalizator.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<UserRoom> UserRooms => Set<UserRoom>();
    public DbSet<Furniture> Furniture => Set<Furniture>();
    public DbSet<Shelf> Shelves => Set<Shelf>();
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserRoom>()
            .HasKey(userRoom => new { userRoom.AppUserId, userRoom.RoomId });
    }
}