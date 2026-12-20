
using System.Net.Http.Json;
using Grpc.Net.Client;
using Shared.Contracts;
using Shared.Contracts.Messages;
using Microsoft.AspNetCore.SignalR.Client;

// ==========================================
// PHAN 1: SIGNALR CLIENT
// ==========================================

Console.WriteLine("================================");
Console.WriteLine("         SIGNALR CLIENT");
Console.WriteLine("================================");

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5103/notificationHub")
    .WithAutomaticReconnect()
    .Build();

// Dang ky lang nghe su kien hoan thanh
connection.On<LearningRequestCompletedEvent>(
    "LearningRequestCompleted",
    completedEvent =>
    {
        Console.WriteLine("\n================================");
        Console.WriteLine("      NHAN THONG BAO SIGNALR");
        Console.WriteLine("================================");

        Console.WriteLine($"Event ID: {completedEvent.EventId}");
        Console.WriteLine($"Request ID: {completedEvent.RequestId}");
        Console.WriteLine($"Ma sinh vien: {completedEvent.StudentCode}");

        Console.WriteLine("\nKet qua tra cuu:");
        Console.WriteLine(completedEvent.Result);

        Console.WriteLine(
            $"Thoi gian: {completedEvent.OccurredAtUtc}");

        Console.WriteLine("================================");
    }
);

try
{
    await connection.StartAsync();

    Console.WriteLine("Da ket noi SignalR thanh cong!");
    Console.WriteLine("Dang cho thong bao tu StudentService...");

    // ==========================================
    // PHAN 2: GRPC CLIENT - SINH VIEN
    // ==========================================

    Console.WriteLine("\n================================");
    Console.WriteLine("       GRPC STUDENT CLIENT");
    Console.WriteLine("================================");

    using var studentChannel =
        GrpcChannel.ForAddress("http://localhost:5105");

    var studentClient =
        new StudentGrpc.StudentGrpcClient(studentChannel);

    Console.WriteLine("\n=== DANH SACH SINH VIEN ===");

    var studentList = await studentClient.GetAllStudentsAsync(
        new EmptyRequest()
    );

    foreach (var student in studentList.Students)
    {
        Console.WriteLine(
            $"ID: {student.Id} | " +
            $"Ma SV: {student.StudentCode} | " +
            $"Ho ten: {student.FullName} | " +
            $"Email: {student.Email} | " +
            $"Lop: {student.ClassName}"
        );
    }

    Console.WriteLine("\n=== TIM SINH VIEN THEO ID ===");

    var studentDetail = await studentClient.GetStudentByIdAsync(
        new StudentIdRequest { Id = 1 }
    );

    Console.WriteLine($"Ma SV: {studentDetail.StudentCode}");
    Console.WriteLine($"Ho ten: {studentDetail.FullName}");
    Console.WriteLine($"Email: {studentDetail.Email}");
    Console.WriteLine($"Lop: {studentDetail.ClassName}");

    // ==========================================
    // PHAN 3: GRPC CLIENT - MON HOC
    // ==========================================

    Console.WriteLine("\n================================");
    Console.WriteLine("        GRPC COURSE CLIENT");
    Console.WriteLine("================================");

    using var courseChannel =
        GrpcChannel.ForAddress("http://localhost:5106");

    var courseClient =
        new CourseGrpc.CourseGrpcClient(courseChannel);

    Console.WriteLine("\n=== DANH SACH MON HOC ===");

    var courseList = await courseClient.GetAllCoursesAsync(
        new EmptyCourseRequest()
    );

    foreach (var course in courseList.Courses)
    {
        Console.WriteLine(
            $"ID: {course.Id} | " +
            $"Ma MH: {course.CourseCode} | " +
            $"Ten MH: {course.CourseName} | " +
            $"So tin chi: {course.Credits} | " +
            $"Hoc ky: {course.Semester}"
        );
    }

    Console.WriteLine("\n=== TIM MON HOC THEO ID ===");

    var courseDetail = await courseClient.GetCourseByIdAsync(
        new CourseIdRequest { Id = 1 }
    );

    Console.WriteLine($"Ma mon: {courseDetail.CourseCode}");
    Console.WriteLine($"Ten mon: {courseDetail.CourseName}");
    Console.WriteLine($"Tin chi: {courseDetail.Credits}");
    Console.WriteLine($"Hoc ky: {courseDetail.Semester}");

    // ==========================================
    // PHAN 4: GRAPHQL CLIENT
    // ==========================================

    Console.WriteLine("\n================================");
    Console.WriteLine("         GRAPHQL CLIENT");
    Console.WriteLine("================================");

    using HttpClient httpClient = new HttpClient();

    var query = new
    {
        query = @"
            query {
                students {
                    studentCode
                    fullName
                }
            }"
    };

    var response = await httpClient.PostAsJsonAsync(
        "http://localhost:5103/graphql",
        query
    );

    Console.WriteLine("Ma trang thai: " + response.StatusCode);

    var result = await response.Content.ReadAsStringAsync();

    Console.WriteLine("Ket qua GraphQL:");
    Console.WriteLine(result);

    // ==========================================
    // PHAN 5: CHO THONG BAO SIGNALR
    // ==========================================

    Console.WriteLine("\n================================");
    Console.WriteLine(" SIGNALR DANG LANG NGHE SU KIEN");
    Console.WriteLine("================================");

    Console.WriteLine("Hay gui yeu cau tra cuu moi tu PowerShell.");
    Console.WriteLine("Nhan phim bat ky de ket thuc.");

    Console.ReadKey();
}
catch (Exception ex)
{
    Console.WriteLine("\nLOI KHI CHAY LEARNING CLIENT:");
    Console.WriteLine(ex.Message);
}
finally
{
    await connection.DisposeAsync();
}
