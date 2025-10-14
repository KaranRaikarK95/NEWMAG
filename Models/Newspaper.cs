using System;

namespace NewMag.WinApp.Models
{
    public class Newspaper
    {
        public int Id { get; set; }
        public string Language { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int Sold { get; set; }
        public int Wastages { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}