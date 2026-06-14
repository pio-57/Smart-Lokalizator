using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLokalizator.Api.Models
{
    public class Furniture
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int RoomId { get; set; }
        public Room? Room { get; set; } = null!;

        public List<Shelf> Shelves { get; set; } = new();
    }
}
