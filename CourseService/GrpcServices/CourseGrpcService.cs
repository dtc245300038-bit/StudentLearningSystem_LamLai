
using CourseService.Data;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts;

namespace CourseService.GrpcServices;

public class CourseGrpcService : CourseGrpc.CourseGrpcBase
{
    private readonly CourseDbContext _db;

    public CourseGrpcService(CourseDbContext db)
    {
        _db = db;
    }

    // Chuc nang 1: Lay danh sach tat ca mon hoc
    public override async Task<CourseListResponse> GetAllCourses(
        EmptyCourseRequest request,
        ServerCallContext context)
    {
        var courses = await _db.Courses
            .AsNoTracking()
            .ToListAsync();

        var response = new CourseListResponse();

        foreach (var course in courses)
        {
            response.Courses.Add(new CourseResponse
            {
                Id = course.Id,
                CourseCode = course.CourseCode,
                CourseName = course.CourseName,
                Credits = course.Credits,
                Semester = course.Semester
            });
        }

        return response;
    }

    // Chuc nang 2: Tim mon hoc theo ID
    public override async Task<CourseResponse> GetCourseById(
        CourseIdRequest request,
        ServerCallContext context)
    {
        var course = await _db.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Id);

        if (course == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Khong tim thay mon hoc."
                )
            );
        }

        return new CourseResponse
        {
            Id = course.Id,
            CourseCode = course.CourseCode,
            CourseName = course.CourseName,
            Credits = course.Credits,
            Semester = course.Semester
        };
    }
}
