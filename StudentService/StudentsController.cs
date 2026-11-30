
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentService.Data;
using StudentService.Models;

namespace StudentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly StudentDbContext _db;

    public StudentsController(StudentDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetStudents(
        [FromQuery] string? keyword)
    {
        var query = _db.Students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(s =>
                s.FullName.Contains(keyword) ||
                s.StudentCode.Contains(keyword));
        }

        return Ok(await query.ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetStudent(int id)
    {
        var student = await _db.Students
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
            return NotFound(new { message = "Khong tim thay sinh vien" });

        return Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudent(Student student)
    {
        student.Id = 0;
        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetStudent),
            new { id = student.Id },
            student);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(
        int id, Student updatedStudent)
    {
        var student = await _db.Students
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
            return NotFound(new { message = "Khong tim thay sinh vien" });

        student.StudentCode = updatedStudent.StudentCode;
        student.FullName = updatedStudent.FullName;
        student.Email = updatedStudent.Email;
        student.ClassName = updatedStudent.ClassName;

        await _db.SaveChangesAsync();

        return Ok(student);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _db.Students
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
            return NotFound(new { message = "Khong tim thay sinh vien" });

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Xoa sinh vien thanh cong" });
    }
}
