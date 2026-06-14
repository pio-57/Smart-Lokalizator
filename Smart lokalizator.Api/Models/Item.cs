using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLokalizator.Api.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int ShelfId { get; set; }
        public Shelf? Shelf { get; set; } = null!;
    }
}
