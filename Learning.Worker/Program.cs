using Learning.Data;
using Learning.Worker;
using Microsoft.EntityFrameworkCore;

// Cho phep gRPC su dung HTTP/2 khong ma hoa
AppContext.SetSwitch(
    "System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport",
    true);

var builder = Host.CreateApplicationBuilder(args);

// Ket noi den database learning.db dung chung voi StudentService
var learningDbPath = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..",
        "StudentService",
        "learning.db"));

// Dang ky LearningDbContext
builder.Services.AddDbContext<LearningDbContext>(options =>
    options.UseSqlite($"Data Source={learningDbPath}"));

// Dang ky Worker
builder.Services.AddHostedService<LearningWorker>();

var host = builder.Build();

await host.RunAsync();