using Game.Api;
using Game.Messaging;
using Game.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Render zadaje port kroz promenljivu PORT; lokalno je 8080.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var databaseUrl = builder.Configuration["DATABASE_URL"]
    ?? throw new InvalidOperationException("Nedostaje DATABASE_URL");
var rabbitUrl = builder.Configuration["RABBITMQ_URL"]
    ?? throw new InvalidOperationException("Nedostaje RABBITMQ_URL");

builder.Services.AddDbContext<GameDbContext>(o =>
    o.UseNpgsql(PostgresConnectionString.From(databaseUrl)));
builder.Services.AddSingleton(new RabbitMqConnection(rabbitUrl));
builder.Services.AddSignalR();

var app = builder.Build();

app.MapGet("/", () => "Game API radi");

app.MapGet("/health", async (GameDbContext db, RabbitMqConnection rabbit, CancellationToken ct) =>
{
    var postgres = await db.Database.CanConnectAsync(ct);
    var broker = await rabbit.CanConnectAsync(ct);
    return Results.Json(new { postgres, rabbitmq = broker },
        statusCode: postgres && broker ? 200 : 503);
});

app.MapHub<GameHub>("/hubs/game");

app.Run();
