using Microsoft.EntityFrameworkCore;
using NewMag.WinApp.Models;
using System.IO;

namespace NewMag.WinApp.Data
{
    public class AppDbContext : DbContext
    {
        private const string DbFile = "newmag.db";

        public DbSet<User> Users { get; set; }
        public DbSet<Magazine> Magazines { get; set; }
        public DbSet<Newspaper> Newspapers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Vendor> Vendors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var path = Path.Combine(System.AppContext.BaseDirectory, DbFile);
            optionsBuilder.UseSqlite($"Data Source={path}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasKey(u => u.Id);
            modelBuilder.Entity<Magazine>().HasKey(m => m.Id);
            modelBuilder.Entity<Newspaper>().HasKey(n => n.Id);
            modelBuilder.Entity<Customer>().HasKey(c => c.Id);
            modelBuilder.Entity<Vendor>().HasKey(v => v.Id);

            base.OnModelCreating(modelBuilder);
        }
    }
}