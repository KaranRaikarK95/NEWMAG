using System;

namespace NewMag.WinApp.Models
{
    public class Magazine
    {
        public int Id { get; set; }
        public string Language { get; set; }
        public string Type { get; set; }
        public int Quantity { get; set; }
        public int Sold { get; set; }
        public int Wastages { get; set; }
        public string Title { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}