
using Microsoft.EntityFrameworkCore;
using StudentService.Data;
using StudentService.GraphQL;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5103");

builder.Services.AddControllers();

builder.Services.AddDbContext<StudentDbContext>(options =>
    options.UseSqlite("Data Source=students.db"));

// Dang ky GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<StudentDbContext>();

    db.Database.EnsureCreated();
}

app.MapControllers();

// Tao endpoint GraphQL
app.MapGraphQL("/graphql");

app.MapGet("/", () => "Student Service is running.");

app.Run();
