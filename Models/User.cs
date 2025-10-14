using System;

namespace NewMag.WinApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public string PinCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // Hash in production
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}