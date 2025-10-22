using AuthSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Role>().HasData(
                  new Role { Id = 1, Name = "User" },
                  new Role { Id = 2, Name = "Admin" }
              );
        }
    }
}
