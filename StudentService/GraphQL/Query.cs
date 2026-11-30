
using Microsoft.EntityFrameworkCore;
using StudentService.Data;
using StudentService.Models;

namespace StudentService.GraphQL;

public class Query
{
    public async Task<List<Student>> GetStudents(
        [Service] StudentDbContext db)
    {
        return await db.Students.ToListAsync();
    }

    public async Task<Student?> GetStudentById(
        int id,
        [Service] StudentDbContext db)
    {
        return await db.Students
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}
