using Koda.Models;
using Microsoft.EntityFrameworkCore;

namespace Koda.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>().HasIndex(u => u.Email).IsUnique();
            b.Entity<User>().HasData(
                new User { Id = 1, Email = "monica@koda.com", Role = "Administrator", PasswordHash = "SEED" },
                new User { Id = 2, Email = "lily@koda.com", Role = "POStaff", PasswordHash = "SEED" },
                new User { Id = 3, Email = "inventory@koda.com", Role = "Inventory", PasswordHash = "SEED" },
                new User { Id = 4, Email = "planner@koda.com", Role = "Planner", PasswordHash = "SEED" },
                new User { Id = 5, Email = "monizarielilyssa04@gmail.com",Role = "Administrator", PasswordHash = "SEED" }
            );
        }
    }
}