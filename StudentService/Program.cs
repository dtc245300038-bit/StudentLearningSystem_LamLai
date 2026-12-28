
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
    options.ListenAnyIP(5103, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http1;
    });

    // gRPC - HTTP/2
    options.ListenAnyIP(5105, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2;
    });
});

// ==========================================
// 2. DANG KY CAC DICH VU
// ==========================================

builder.Services.AddControllers();

builder.Services.AddSignalR();

builder.Services.AddHostedService<LearningEventSubscriber>();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>();

builder.Services.AddGrpc();

// ==========================================
// 3. CAU HINH DATABASE
// ==========================================

string studentDbPath = builder.Configuration["Database:StudentDbPath"]
    ?? "students.db";

string learningDbPath = builder.Configuration["Database:LearningDbPath"]
    ?? "learning.db";

builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlite($"Data Source={studentDbPath}"));

builder.Services.AddDbContext<LearningDbContext>(options =>
    options.UseSqlite($"Data Source={learningDbPath}"));

// ==========================================
// 4. BUILD APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// 5. KHOI TAO DATABASE
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<StudentDbContext>();

    db.Database.EnsureCreated();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<LearningDbContext>();

    db.Database.EnsureCreated();
}

// ==========================================
// 6. KHAI BAO CAC ENDPOINT
// ==========================================

app.MapControllers();

app.MapHub<NotificationHub>("/notificationHub");

app.MapGraphQL("/graphql");

app.MapGrpcService<StudentGrpcService>();

app.MapGet("/", () => "Student Service is running.");

// ==========================================
// 7. CHAY UNG DUNG
// ==========================================

app.Run();
