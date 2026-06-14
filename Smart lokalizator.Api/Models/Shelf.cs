using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLokalizator.Api.Models
{
    public class Shelf
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int FurnitureId { get; set; }
        public Furniture? Furniture { get; set; } = null!;

        public List<Item> Items { get; set; } = new();
    }
}
