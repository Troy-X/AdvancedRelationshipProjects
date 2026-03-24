using AdvancedRelationship.Models.SchoolSystem;
using Microsoft.EntityFrameworkCore;

namespace AdvancedRelationship.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Accounting" },
                new Department { Id = 2, Name = "Economics" },
                new Department { Id = 3, Name = "Computer Science" },
                new Department { Id = 4, Name = "Business Administration" }
            );

        }
    }
}
