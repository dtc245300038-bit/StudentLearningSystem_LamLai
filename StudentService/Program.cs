
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using StudentService.Data;
using StudentService.GraphQL;
using StudentService.Hubs;
using StudentService.GrpcServices;
using StudentService.Events;
using Learning.Data;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. CAU HINH KESTREL
// ==========================================

builder.WebHost.ConfigureKestrel(options =>
{
    // REST API, SignalR va GraphQL - HTTP/1
    options.ListenLocalhost(5103, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http1;
    });

    // gRPC - HTTP/2
    options.ListenLocalhost(5105, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2;
    });
});

// ==========================================
// 2. DANG KY CAC DICH VU
// ==========================================

// REST API
builder.Services.AddControllers();

// SignalR
builder.Services.AddSignalR();

// RabbitMQ Event Subscriber
builder.Services.AddHostedService<LearningEventSubscriber>();

// GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>();

// gRPC
builder.Services.AddGrpc();

// Student Database
builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlite("Data Source=students.db"));

// Learning Request Database
// Learning Request Database
// Learning Request Database
string learningDbPath = System.IO.Path.Combine(
    System.IO.Directory.GetCurrentDirectory(),
    "learning.db"
);

builder.Services.AddDbContext<LearningDbContext>(options =>
{
    options.UseSqlite("Data Source=" + learningDbPath);
});
builder.Services.AddDbContext<LearningDbContext>(options =>
    options.UseSqlite($"Data Source={learningDbPath}"));

builder.Services.AddDbContext<LearningDbContext>(options =>
    options.UseSqlite($"Data Source={learningDbPath}"));

// ==========================================
// 3. BUILD APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// 4. KHOI TAO DATABASE
// ==========================================

// Khoi tao Student Database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<StudentDbContext>();

    db.Database.EnsureCreated();
}

// Khoi tao Learning Database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<LearningDbContext>();

    db.Database.EnsureCreated();
}

// ==========================================
// 5. KHAI BAO CAC ENDPOINT
// ==========================================

// REST API
app.MapControllers();

// SignalR Hub
app.MapHub<NotificationHub>("/notificationHub");

// GraphQL
app.MapGraphQL("/graphql");

// gRPC
app.MapGrpcService<StudentGrpcService>();

// Trang kiem tra StudentService
app.MapGet("/", () => "Student Service is running.");

// ==========================================
// 6. CHAY UNG DUNG
// ==========================================

app.Run();
