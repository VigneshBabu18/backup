using KnowledgeBasePortal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeBasePortal.Api.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "Contributor" },
                new Role { Id = 3, Name = "User" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "System Admin",
                    EmployeeId = "ADMIN001",
                    Email = "admin@relevantz.com",
                    PasswordHash = "$2a$11$VbPqCJXukbp1GdZ1sV9j6OjiMqgAvVSzy8/oVEm5GteUXRCYoPhxa", // hashed "Admin@123"
                    RoleId = 1,
                    IsActive = true
                }
            );

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
