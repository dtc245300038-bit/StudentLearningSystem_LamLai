
using CourseService.Data;
using CourseService.GrpcServices;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. CAU HINH KESTREL
// ==========================================

builder.WebHost.ConfigureKestrel(options =>
{
    // REST API - HTTP/1
    options.ListenAnyIP(5104, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http1;
    });

    // gRPC - HTTP/2
    options.ListenAnyIP(5106, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2;
    });
});

// ==========================================
// 2. DANG KY CAC DICH VU
// ==========================================

builder.Services.AddControllers();

builder.Services.AddGrpc();

// ==========================================
// 3. CAU HINH DATABASE
// ==========================================

string courseDbPath = builder.Configuration["Database:CourseDbPath"]
    ?? "courses.db";

builder.Services.AddDbContext<CourseDbContext>(options =>
    options.UseSqlite($"Data Source={courseDbPath}"));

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
        .GetRequiredService<CourseDbContext>();

    db.Database.EnsureCreated();
}

// ==========================================
// 6. KHAI BAO ENDPOINT
// ==========================================

app.MapControllers();

app.MapGrpcService<CourseGrpcService>();

app.MapGet("/", () => "Course Service is running.");

// ==========================================
// 7. CHAY UNG DUNG
// ==========================================

app.Run();
