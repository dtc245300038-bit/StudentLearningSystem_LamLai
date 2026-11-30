using CourseService.Data;
using CourseService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly CourseDbContext _db;

    public CoursesController(CourseDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetCourses(
        [FromQuery] string? keyword,
        [FromQuery] string? semester)
    {
        var query = _db.Courses.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(c =>
                EF.Functions.Like(c.CourseName, $"%{keyword}%") ||
                EF.Functions.Like(c.CourseCode, $"%{keyword}%"));
        }

        if (!string.IsNullOrWhiteSpace(semester))
        {
            query = query.Where(c => c.Semester == semester);
        }

        return Ok(await query.ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCourse(int id)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
            return NotFound(new { message = "Khong tim thay hoc phan" });

        return Ok(course);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourse(Course course)
    {
        course.Id = 0;
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCourse(int id, Course updatedCourse)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
            return NotFound(new { message = "Khong tim thay hoc phan" });

        course.CourseCode = updatedCourse.CourseCode;
        course.CourseName = updatedCourse.CourseName;
        course.Credits = updatedCourse.Credits;
        course.Semester = updatedCourse.Semester;

        await _db.SaveChangesAsync();
        return Ok(course);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
            return NotFound(new { message = "Khong tim thay hoc phan" });

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Xoa hoc phan thanh cong" });
    }
}