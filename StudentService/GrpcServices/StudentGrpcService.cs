
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts;
using StudentService.Data;

namespace StudentService.GrpcServices;

public class StudentGrpcService : StudentGrpc.StudentGrpcBase
{
    private readonly StudentDbContext _db;

    public StudentGrpcService(StudentDbContext db)
    {
        _db = db;
    }

    public override async Task<StudentListResponse> GetAllStudents(
        EmptyRequest request,
        ServerCallContext context)
    {
        var students = await _db.Students
            .AsNoTracking()
            .ToListAsync();

        var response = new StudentListResponse();

        foreach (var student in students)
        {
            response.Students.Add(new StudentResponse
            {
                Id = student.Id,
                StudentCode = student.StudentCode,
                FullName = student.FullName,
                Email = student.Email,
                ClassName = student.ClassName
            });
        }

        return response;
    }

    public override async Task<StudentResponse> GetStudentById(
        StudentIdRequest request,
        ServerCallContext context)
    {
        var student = await _db.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Id);

        if (student == null)
        {
            throw new RpcException(
                new Status(StatusCode.NotFound, "Khong tim thay sinh vien.")
            );
        }

        return new StudentResponse
        {
            Id = student.Id,
            StudentCode = student.StudentCode,
            FullName = student.FullName,
            Email = student.Email,
            ClassName = student.ClassName
        };
    }
}
