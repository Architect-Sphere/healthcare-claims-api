using HealthcareClaims.Infrastructure.Data;
using HealthcareClaims.Infrastructure.Messaging;
using HealthcareClaims.Infrastructure.Messaging.Consumers;
using HealthcareClaims.Infrastructure.Messaging.Producers;
using Microsoft.EntityFrameworkCore;
using HealthcareClaims.Worker;
using Microsoft.Extensions.Caching.StackExchangeRedis;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<KafkaSettings>(
    builder.Configuration.GetSection("Kafka"));

var connectionString =
    builder.Configuration.GetConnectionString(
        "ClaimsDatabase");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "ClaimsDatabase connection string is missing.");
}

builder.Services.AddDbContext<ClaimsDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration =
        builder.Configuration.GetConnectionString("Redis");

    options.InstanceName = "HealthcareClaims:";
});

builder.Services.AddScoped<ClaimEventConsumer>();

builder.Services.AddSingleton<ClaimEventProducer>();

builder.Services.AddHostedService<OutboxDispatcher>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();