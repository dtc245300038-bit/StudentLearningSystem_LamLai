
using System.Text;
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
        // 1. Ket noi RabbitMQ
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = _configuration.GetValue<int>("RabbitMQ:Port", 5672),
            UserName = _configuration["RabbitMQ:UserName"] ?? "admin",
            Password = _configuration["RabbitMQ:Password"] ?? ""
        };

        var queueName =
            _configuration["RabbitMQ:QueueName"] ?? "learning.queue";

        // Cau hinh Event Bus Bai 7
        const string exchangeName = "learning.events";
        const string routingKey = "learning.request.completed";

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

        // 2. Tao Topic Exchange cho Bai 7
        await channel.ExchangeDeclareAsync(
            exchange: exchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        // 3. Khai bao queue xu ly cong viec Bai 6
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

                // 4. Lay thong tin sinh vien qua gRPC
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

                // 5. Lay danh sach mon hoc qua gRPC
                using var courseChannel =
                    GrpcChannel.ForAddress("http://localhost:5106");

                var courseClient =
                    new CourseGrpc.CourseGrpcClient(courseChannel);

                var courses = await courseClient.GetAllCoursesAsync(
                    new EmptyCourseRequest());

                // 6. Tong hop du lieu hoc tap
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

                // 7. Cap nhat database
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

                // 8. Tao su kien LearningRequestCompletedEvent
                var completedEvent = new LearningRequestCompletedEvent
                {
                    // Dung RequestId lam EventId de giu ID on dinh
                    // neu message duoc gui lai va xu ly lai.
                    EventId = message.RequestId,
                    EventVersion = 1,
                    RequestId = message.RequestId,
                    StudentCode = message.StudentCode,
                    Result = resultJson,
                    OccurredAtUtc = DateTime.UtcNow
                };

                // 9. Chuyen Event thanh JSON
                var eventJson =
                    JsonSerializer.Serialize(completedEvent);

                var eventBody =
                    Encoding.UTF8.GetBytes(eventJson);

                var properties = new BasicProperties
                {
                    ContentType = "application/json",
                    DeliveryMode = DeliveryModes.Persistent
                };

                // 10. Phat su kien len Topic Exchange
                await channel.BasicPublishAsync(
                    exchange: exchangeName,
                    routingKey: routingKey,
                    mandatory: false,
                    basicProperties: properties,
                    body: eventBody,
                    cancellationToken: stoppingToken);

                _logger.LogInformation(
                    "Da phat su kien {EventId} cho yeu cau {RequestId}",
                    completedEvent.EventId,
                    completedEvent.RequestId);

                // 11. ACK sau khi xu ly va phat su kien thanh cong
                await channel.BasicAckAsync(
                    eventArgs.DeliveryTag,
                    multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Loi khi xu ly message.");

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

                // NACK message neu xu ly that bai
                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
        };

        // 12. Bat dau lang nghe queue
        await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        _logger.LogInformation(
            "Learning.Worker dang lang nghe queue: {QueueName}",
            queueName);

        _logger.LogInformation(
            "Learning.Worker da ket noi Topic Exchange: {ExchangeName}",
            exchangeName);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }
}
