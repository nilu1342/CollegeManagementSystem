using CollegeManagementAPI3.Models;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementAPI3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Mark> Marks { get; set; }
        public DbSet<Fee> Fees { get; set; }
    }
}
