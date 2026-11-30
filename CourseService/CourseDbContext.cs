using CourseService.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Data;

public class CourseDbContext : DbContext
{
    public CourseDbContext(
        DbContextOptions<CourseDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>().HasData(
            new Course
            {
                Id = 1,
                CourseCode = "CS101",
                CourseName = "Lap trinh C#",
                Credits = 3,
                Semester = "HK1"
            },
            new Course
            {
                Id = 2,
                CourseCode = "CS102",
                CourseName = "Co so du lieu",
                Credits = 3,
                Semester = "HK1"
            },
            new Course
            {
                Id = 3,
                CourseCode = "CS103",
                CourseName = "Lap trinh mang",
                Credits = 4,
                Semester = "HK2"
            },
            new Course
            {
                Id = 4,
                CourseCode = "CS104",
                CourseName = "Lap trinh Web",
                Credits = 3,
                Semester = "HK2"
            }
        );
    }
}