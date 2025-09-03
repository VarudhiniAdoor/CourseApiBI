using CourseApiBI.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseApiBI.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Learner> Learners { get; set; }
        public DbSet<Batch> Batches { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<RequestForm> RequestForms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { DeptId = 1, DeptName = "Computer Science" },
                new Department { DeptId = 2, DeptName = "Electronics" },
                new Department { DeptId = 3, DeptName = "Mechanical" },
                new Department { DeptId = 4, DeptName = "Civil" },
                new Department { DeptId = 5, DeptName = "IT" }
            );
            modelBuilder.Entity<Enrollment>()
           .HasOne(e => e.Course)
           .WithMany(c => c.Enrollments)
           .HasForeignKey(e => e.CourseId)
           .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
