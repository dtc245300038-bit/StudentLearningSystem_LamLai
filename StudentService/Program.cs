
using Learning.Data;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using StudentService.Data;
using StudentService.GraphQL;
using StudentService.Hubs;
using StudentService.GrpcServices;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    // REST API, SignalR va GraphQL
    options.ListenLocalhost(5103, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http1;
    });

    // gRPC su dung HTTP/2
    options.ListenLocalhost(5105, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2;
    });
});

// REST API
builder.Services.AddControllers();

// SignalR
builder.Services.AddSignalR();

// GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>();

// gRPC
builder.Services.AddGrpc();

// Database Student
builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlite("Data Source=students.db"));

// Database Learning Request
// Luu trong thu muc goc cua solution
var learningDbPath = System.IO.Path.Combine(
    Directory.GetCurrentDirectory(),
    "learning.db");

builder.Services.AddDbContext<LearningDbContext>(options =>
    options.UseSqlite($"Data Source={learningDbPath}"));

// Build application
var app = builder.Build();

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

// REST API endpoint
app.MapControllers();

// SignalR endpoint
app.MapHub<NotificationHub>("/notificationHub");

// GraphQL endpoint
app.MapGraphQL("/graphql");

// gRPC endpoint
app.MapGrpcService<StudentGrpcService>();

app.MapGet("/", () => "Student Service is running.");

app.Run();
