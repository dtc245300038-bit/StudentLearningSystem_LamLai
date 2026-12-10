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

// Database
builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlite("Data Source=students.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<StudentDbContext>();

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
