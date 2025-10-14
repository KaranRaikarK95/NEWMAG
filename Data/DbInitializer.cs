using NewMag.WinApp.Data;
using NewMag.WinApp.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace NewMag.WinApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            try
            {
                context.Database.EnsureCreated();

                // Check if data already exists
                if (context.Users.Any())
                    return;

                // Seed sample user
                var user = new User
                {
                    Name = "Admin",
                    Email = "admin@newmag.com",
                    Username = "admin",
                    Password = "admin123", // Hash in production
                    DateOfBirth = DateTime.Parse("1990-01-01"),
                    Gender = "Male",
                    MobileNo = "9999999999",
                    Address = "Karwar",
                    PinCode = "581301",
                    City = "Karwar",
                    State = "Karnataka",
                    Country = "India"
                };

                context.Users.Add(user);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}");
            }
        }
    }
}