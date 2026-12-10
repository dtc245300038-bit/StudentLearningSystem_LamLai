
using CourseService.Data;
using CourseService.GrpcServices;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    // REST API - HTTP/1
    options.ListenLocalhost(5104, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http1;
    });

    // gRPC - HTTP/2
    options.ListenLocalhost(5106, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2;
    });
});

builder.Services.AddControllers();
builder.Services.AddGrpc();

builder.Services.AddDbContext<CourseDbContext>(options =>
    options.UseSqlite("Data Source=courses.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<CourseDbContext>();

    db.Database.EnsureCreated();
}

app.MapControllers();
app.MapGrpcService<CourseGrpcService>();

app.MapGet("/", () => "Course Service is running.");

app.Run();
