using Game.Api;
using Game.Api.Health;
using Game.Contracts;
using Game.Messaging;
using Game.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Env varijable su vec deo konfiguracije (DATABASE_URL, RABBITMQ_URL).
var databaseUrl = builder.Configuration["DATABASE_URL"]
    ?? throw new InvalidOperationException("Nedostaje env varijabla DATABASE_URL.");
var rabbitUrl = builder.Configuration["RABBITMQ_URL"]
    ?? throw new InvalidOperationException("Nedostaje env varijabla RABBITMQ_URL.");

builder.Services.AddDbContext<GameDbContext>(o =>
    o.UseNpgsql(PostgresConnectionString.From(databaseUrl)));
builder.Services.AddSingleton(new RabbitMqConnection(rabbitUrl));

// Persistence modul (prijem dogadjaja iz RabbitMQ-a i upis u bazu) se ovde registruje
// kao BackgroundService, kad dodju dogadjaji: builder.Services.AddHostedService<...>();

builder.Services.AddSignalR();

builder.Services.AddHealthChecks()
    .AddDbContextCheck<GameDbContext>("postgres")
    .AddCheck<RabbitMqHealthCheck>("rabbitmq");

var app = builder.Build();

app.MapGet("/", () => "Kavga do sabajle API radi");

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = HealthResponse.WriteJson,
});

app.MapHub<GameHub>(HubRoutes.Game);

app.Run();
