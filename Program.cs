using System.Text.Json;
using KeyMaster.Endpoints;
using KeyMaster.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

builder.Services.AddSingleton<LessonRepository>();
builder.Services.AddSingleton<KeyboardLayoutService>();
builder.Services.AddSingleton<LocalizationService>();
builder.Services.AddSingleton<AnalyticsService>();

var app = builder.Build();

app.UseStaticFiles();
app.MapKeyMasterApi();

app.MapGet("/", (IWebHostEnvironment env) =>
{
    var indexPath = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "index.html");
    return Results.File(indexPath, "text/html; charset=utf-8");
});

app.Run();
