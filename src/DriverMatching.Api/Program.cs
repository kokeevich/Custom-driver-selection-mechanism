using DriverMatching.Api.Middleware;
using DriverMatching.Api.Services;
using DriverMatching.Api.Settings;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// ── Конфигурация ─────────────────────────────────────────────────────────
builder.Services.Configure<MapSettings>(
    builder.Configuration.GetSection("MapSettings"));

builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("Settings"));

// ── Сервисы ───────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "DriverMatching API",
        Version = "v1",
        Description = "API подбора водителей на заказы на прямоугольной карте N×M."
    });

    // Подключаем XML-комментарии, если есть
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// HttpClient для randomnumberapi.com
builder.Services.AddHttpClient<IRandomNumberService, RandomNumberService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(5);
});

// Синглтон карты и сервиса поиска
builder.Services.AddSingleton<DriverMapService>();

// ── Приложение ────────────────────────────────────────────────────────────
var app = builder.Build();

// Ограничение параллельных запросов
var parallelLimit = app.Services
    .GetRequiredService<IOptions<AppSettings>>()
    .Value.ParallelLimit;

app.UseMiddleware<ParallelLimitMiddleware>(parallelLimit);

// Swagger доступен всегда (учебный проект)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "DriverMatching API v1");
    options.RoutePrefix = string.Empty; // Swagger на корневом URL: http://localhost:5000/
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Для интеграционных тестов
public partial class Program { }
