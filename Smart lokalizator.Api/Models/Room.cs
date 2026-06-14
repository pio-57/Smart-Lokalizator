using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLokalizator.Api.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public List<UserRoom> UserRooms { get; set; } = new();
    public List<Furniture> Furniture { get; set; } = new();
}