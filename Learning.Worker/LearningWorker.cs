
using System.Text.Json;
using Grpc.Net.Client;
using Learning.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Contracts;
using Shared.Contracts.Messages;

namespace Learning.Worker;

public class LearningWorker : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<LearningWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public LearningWorker(
        IConfiguration configuration,
        ILogger<LearningWorker> logger,
        IServiceScopeFactory scopeFactory)
    {
        _configuration = configuration;
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = _configuration.GetValue<int>("RabbitMQ:Port", 5672),
            UserName = _configuration["RabbitMQ:UserName"] ?? "admin",
            Password = _configuration["RabbitMQ:Password"] ?? ""
        };

        var queueName =
            _configuration["RabbitMQ:QueueName"] ?? "learning.queue";

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            LearningJobMessage? message = null;

            try
            {
                var body = eventArgs.Body.ToArray();

                message =
                    JsonSerializer.Deserialize<LearningJobMessage>(body);

                if (message == null)
                {
                    throw new Exception("Message khong hop le.");
                }

                _logger.LogInformation(
                    "Dang xu ly yeu cau {RequestId}",
                    message.RequestId);

                // 1. Lay thong tin sinh vien qua gRPC
                using var studentChannel =
                    GrpcChannel.ForAddress("http://localhost:5105");

                var studentClient =
                    new StudentGrpc.StudentGrpcClient(studentChannel);

                var students = await studentClient.GetAllStudentsAsync(
                    new EmptyRequest());

                var student = students.Students.FirstOrDefault(
                    x => x.StudentCode == message.StudentCode);

                if (student == null)
                {
                    throw new Exception("Khong tim thay sinh vien.");
                }

                // 2. Lay danh sach mon hoc qua gRPC
                using var courseChannel =
                    GrpcChannel.ForAddress("http://localhost:5106");

                var courseClient =
                    new CourseGrpc.CourseGrpcClient(courseChannel);

                var courses = await courseClient.GetAllCoursesAsync(
                    new EmptyCourseRequest());

                // 3. Tong hop du lieu hoc tap
                var result = new
                {
                    StudentCode = student.StudentCode,
                    FullName = student.FullName,
                    Email = student.Email,
                    ClassName = student.ClassName,
                    TotalCourses = courses.Courses.Count,
                    Courses = courses.Courses.Select(c => new
                    {
                        c.CourseCode,
                        c.CourseName,
                        c.Credits,
                        c.Semester
                    }).ToList()
                };

                var resultJson = JsonSerializer.Serialize(
                    result,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                // 4. Tao scope va cap nhat database
                using var scope = _scopeFactory.CreateScope();

                var db = scope.ServiceProvider
                    .GetRequiredService<LearningDbContext>();

                var request = await db.LearningRequests
                    .FirstOrDefaultAsync(
                        x => x.RequestId == message.RequestId,
                        stoppingToken);

                if (request == null)
                {
                    throw new Exception(
                        "Khong tim thay yeu cau trong database.");
                }

                request.Result = resultJson;
                request.Status = "Completed";
                request.CompletedAt = DateTime.UtcNow;

                await db.SaveChangesAsync(stoppingToken);

                _logger.LogInformation(
                    "Da hoan thanh yeu cau {RequestId}",
                    message.RequestId);

                // 5. Xac nhan da xu ly message
                await channel.BasicAckAsync(
                    eventArgs.DeliveryTag,
                    multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Loi khi xu ly message.");

                // Cap nhat trang thai Failed neu xu ly that bai
                if (message != null)
                {
                    try
                    {
                        using var scope = _scopeFactory.CreateScope();

                        var db = scope.ServiceProvider
                            .GetRequiredService<LearningDbContext>();

                        var request = await db.LearningRequests
                            .FirstOrDefaultAsync(
                                x => x.RequestId == message.RequestId);

                        if (request != null)
                        {
                            request.Status = "Failed";
                            await db.SaveChangesAsync();
                        }
                    }
                    catch (Exception dbEx)
                    {
                        _logger.LogError(
                            dbEx,
                            "Khong the cap nhat trang thai Failed.");
                    }
                }

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
        };

        await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        _logger.LogInformation(
            "Learning.Worker dang lang nghe queue: {QueueName}",
            queueName);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
