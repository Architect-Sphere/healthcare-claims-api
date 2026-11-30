using Confluent.Kafka;
using HealthcareClaims.Infrastructure.Messaging;
using HealthcareClaims.Infrastructure.Messaging.Consumers;
using Microsoft.Extensions.Options;

namespace HealthcareClaims.Worker;

public class Worker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly KafkaSettings _settings;

    private readonly ILogger<Worker> _logger;

    public Worker(
        IServiceScopeFactory scopeFactory,
        IOptions<KafkaSettings> settings,
        ILogger<Worker> logger)
    {
        _scopeFactory = scopeFactory;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _settings.BootstrapServers,

            GroupId = "healthcare-claims-worker",

            AutoOffsetReset = AutoOffsetReset.Earliest,

            EnableAutoCommit = false,

            EnableAutoOffsetStore = false
        };

        using var consumer =
            new ConsumerBuilder<string, string>(config).Build();

        consumer.Subscribe("claims.submitted");

        _logger.LogInformation(
            "Healthcare Claims Worker started.");

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(
                        stoppingToken);

                    if (result == null)
                        continue;

                    using var scope = _scopeFactory.CreateScope();

                    var processor = scope.ServiceProvider
                        .GetRequiredService<ClaimEventConsumer>();

                    await processor.ProcessAsync(
                        result.Message.Value,
                        stoppingToken);

                    consumer.Commit(result);

                    _logger.LogInformation(
                        "Committed Kafka offset {Offset}",
                        result.Offset);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(
                        ex,
                        "Kafka consume error.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Claim processing failed. Kafka message will be retried.");

                    await Task.Delay(
                        TimeSpan.FromSeconds(3),
                        stoppingToken);
                }
            }
        }
        finally
        {
            consumer.Close();
        }
    }
}