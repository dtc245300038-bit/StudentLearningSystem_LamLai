
using Learning.Data;
using Learning.Worker;
using Microsoft.EntityFrameworkCore;

// Cho phep gRPC su dung HTTP/2 khong ma hoa
AppContext.SetSwitch(
    "System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport",
    true);

var builder = Host.CreateApplicationBuilder(args);

// ==========================================
// 1. CAU HINH DATABASE
// ==========================================

// Neu co bien moi truong Database__LearningDbPath
// thi su dung duong dan do (khi chay Docker).

// Neu khong co, giu nguyen duong dan cu
// de tiep tuc chay tren Visual Studio.

var learningDbPath =
    builder.Configuration["Database:LearningDbPath"]
    ?? Path.GetFullPath(
        Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "StudentService",
            "learning.db"));

// Dang ky LearningDbContext
builder.Services.AddDbContext<LearningDbContext>(options =>
    options.UseSqlite($"Data Source={learningDbPath}"));

// ==========================================
// 2. DANG KY WORKER
// ==========================================

builder.Services.AddHostedService<LearningWorker>();

// ==========================================
// 3. BUILD VA CHAY UNG DUNG
// ==========================================

var host = builder.Build();

await host.RunAsync();
