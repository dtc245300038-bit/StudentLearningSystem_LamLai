using CourseService.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5104");

builder.Services.AddControllers();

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

app.MapGet("/", () => "Course Service is running.");

app.Run();