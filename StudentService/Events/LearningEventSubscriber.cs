
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using StudentService.Hubs;
using Shared.Contracts.Messages;

namespace StudentService.Events;

public class LearningEventSubscriber : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<LearningEventSubscriber> _logger;
    private readonly IHubContext<NotificationHub> _hubContext;

    private const string ExchangeName = "learning.events";
    private const string QueueName = "studentservice.learning.completed";
    private const string RoutingKey = "learning.request.completed";

    public LearningEventSubscriber(
        IConfiguration configuration,
        ILogger<LearningEventSubscriber> logger,
        IHubContext<NotificationHub> hubContext)
    {
        _configuration = configuration;
        _logger = logger;
        _hubContext = hubContext;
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

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

        // Tao Topic Exchange
        await channel.ExchangeDeclareAsync(
            exchange: ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        // Tao queue rieng cho Subscriber
        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        // Ket noi queue voi Exchange bang Routing Key
        await channel.QueueBindAsync(
            queue: QueueName,
            exchange: ExchangeName,
            routingKey: RoutingKey,
            cancellationToken: stoppingToken);

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, eventArgs) =>
        {
            try
            {
                var body = eventArgs.Body.ToArray();

                var json = Encoding.UTF8.GetString(body);

                var completedEvent =
                    JsonSerializer.Deserialize<LearningRequestCompletedEvent>(
                        json);

                if (completedEvent == null)
                {
                    throw new Exception("Event khong hop le.");
                }

                _logger.LogInformation(
                    "Nhan event {EventId}, RequestId {RequestId}",
                    completedEvent.EventId,
                    completedEvent.RequestId);

                if (completedEvent.EventVersion != 1)
                {
                    throw new Exception(
                        "Phien ban Event khong duoc ho tro.");
                }

                // Gui thong bao realtime qua SignalR
                await _hubContext.Clients.All.SendAsync(
                    "LearningRequestCompleted",
                    new
                    {
                        completedEvent.EventId,
                        completedEvent.RequestId,
                        completedEvent.StudentCode,
                        completedEvent.Result,
                        completedEvent.OccurredAtUtc
                    },
                    stoppingToken);

                _logger.LogInformation(
                    "Da gui SignalR cho yeu cau {RequestId}",
                    completedEvent.RequestId);

                // ACK sau khi xu ly thanh cong
                await channel.BasicAckAsync(
                    eventArgs.DeliveryTag,
                    multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Loi khi xu ly Learning Event.");

                await channel.BasicNackAsync(
                    eventArgs.DeliveryTag,
                    multiple: false,
                    requeue: false);
            }
        };

        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        _logger.LogInformation(
            "LearningEventSubscriber dang lang nghe queue {QueueName}",
            QueueName);

        await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
    }
}
