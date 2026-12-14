
using System.Text.Json;
using Learning.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using Shared.Contracts.Messages;
using StudentService.Data;

namespace StudentService.Controllers;

[ApiController]
[Route("api/learning-requests")]
public class LearningRequestsController : ControllerBase
{
    private readonly StudentDbContext _studentDb;
    private readonly LearningDbContext _learningDb;
    private readonly IConfiguration _configuration;

    public LearningRequestsController(
        StudentDbContext studentDb,
        LearningDbContext learningDb,
        IConfiguration configuration)
    {
        _studentDb = studentDb;
        _learningDb = learningDb;
        _configuration = configuration;
    }

    // POST: api/learning-requests
    [HttpPost]
    public async Task<IActionResult> CreateRequest(
        [FromBody] CreateLearningRequestDto request)
    {
        // 1. Kiem tra ma sinh vien
        if (string.IsNullOrWhiteSpace(request.StudentCode))
        {
            return BadRequest(new
            {
                message = "Ma sinh vien khong duoc de trong."
            });
        }

        var student = await _studentDb.Students
            .FirstOrDefaultAsync(s =>
                s.StudentCode == request.StudentCode);

        if (student == null)
        {
            return NotFound(new
            {
                message = "Khong tim thay sinh vien."
            });
        }

        // 2. Tao yeu cau moi
        var learningRequest = new LearningRequest
        {
            RequestId = Guid.NewGuid(),
            StudentCode = student.StudentCode,
            Status = "Processing",
            CreatedAt = DateTime.UtcNow
        };

        // 3. Luu yeu cau vao database
        _learningDb.LearningRequests.Add(learningRequest);
        await _learningDb.SaveChangesAsync();

        try
        {
            // 4. Tao message gui RabbitMQ
            var message = new LearningJobMessage
            {
                RequestId = learningRequest.RequestId,
                StudentCode = student.StudentCode,
                SubmittedAtUtc = DateTime.UtcNow
            };

            var body = JsonSerializer.SerializeToUtf8Bytes(message);

            var hostName = _configuration["RabbitMQ:HostName"] ?? "localhost";
            var port = _configuration.GetValue<int>("RabbitMQ:Port", 5672);
            var userName = _configuration["RabbitMQ:UserName"] ?? "guest";
            var password = _configuration["RabbitMQ:Password"] ?? "guest";
            var queueName = _configuration["RabbitMQ:QueueName"] ?? "learning.queue";

            var factory = new ConnectionFactory
            {
                HostName = hostName,
                Port = port,
                UserName = userName,
                Password = password
            };

            await using var connection =
                await factory.CreateConnectionAsync(
                    HttpContext.RequestAborted);

            await using var channel =
                await connection.CreateChannelAsync(
                    cancellationToken: HttpContext.RequestAborted);

            // Tao queue neu chua ton tai
            await channel.QueueDeclareAsync(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: HttpContext.RequestAborted);

            // Dam bao message duoc luu ben vung
            var properties = new BasicProperties
            {
                DeliveryMode = DeliveryModes.Persistent
            };

            // 5. Gui message vao RabbitMQ
            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: queueName,
                mandatory: false,
                basicProperties: properties,
                body: body,
                cancellationToken: HttpContext.RequestAborted);
        }
        catch (Exception)
        {
            // Neu gui message that bai, cap nhat trang thai
            learningRequest.Status = "Failed";
            await _learningDb.SaveChangesAsync();

            return StatusCode(503, new
            {
                message = "Khong the gui yeu cau vao RabbitMQ."
            });
        }

        // 6. Tra ve HTTP 202 Accepted
        var response = new
        {
            requestId = learningRequest.RequestId,
            studentCode = learningRequest.StudentCode,
            status = learningRequest.Status,
            message = "Yeu cau da duoc tiep nhan va dang xu ly.",
            statusUrl = $"/api/learning-requests/{learningRequest.RequestId}"
        };

        return AcceptedAtAction(
            nameof(GetRequest),
            new { id = learningRequest.RequestId },
            response);
    }

    // GET: api/learning-requests/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRequest(Guid id)
    {
        var request = await _learningDb.LearningRequests
            .FirstOrDefaultAsync(x => x.RequestId == id);

        if (request == null)
        {
            return NotFound(new
            {
                message = "Khong tim thay yeu cau."
            });
        }

        return Ok(request);
    }
}

// Du lieu dau vao cua API
public class CreateLearningRequestDto
{
    public string StudentCode { get; set; } = string.Empty;
}
