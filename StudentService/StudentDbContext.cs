
using Microsoft.EntityFrameworkCore;
using StudentService.Models;

namespace StudentService.Data;

public class StudentDbContext : DbContext
{
    public StudentDbContext(
        DbContextOptions<StudentDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>().HasData(
            new Student
            {
                Id = 1,
                StudentCode = "SV001",
                FullName = "Nguyen Van An",
                Email = "an@gmail.com",
                ClassName = "CNTT K23"
            },
            new Student
            {
                Id = 2,
                StudentCode = "SV002",
                FullName = "Tran Thi Binh",
                Email = "binh@gmail.com",
                ClassName = "CNTT K23"
            },
            new Student
            {
                Id = 3,
                StudentCode = "SV003",
                FullName = "Le Van Cuong",
                Email = "cuong@gmail.com",
                ClassName = "CNTT K23"
            }
        );
    }
}
