using Courses.Models;
using Microsoft.EntityFrameworkCore;

namespace Courses.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Department> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relationship: Department (1) ---- (Many) Course
        modelBuilder.Entity<Course>()
            .HasOne(c => c.Department)
            .WithMany(d => d.Courses)
            .HasForeignKey(c => c.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        // Data Seeding
        modelBuilder.Entity<Department>().HasData(
            new { StID = 1, Name = "Programming" },
            new { StID = 2, Name = "Databases" }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course { ID = 1, Crs_name = "C#", crs_desc = "C# fundamentals", Duration = 30, DepartmentId = 1 },
            new Course { ID = 2, Crs_name = "ASP.NET Core", crs_desc = "Web API and MVC", Duration = 40, DepartmentId = 1 },
            new Course { ID = 3, Crs_name = "SQL Server", crs_desc = "Database basics", Duration = 25, DepartmentId = 2 }
        );
    }
}