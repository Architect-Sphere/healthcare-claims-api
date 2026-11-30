using HealthcareClaims.Infrastructure.Data;
using HealthcareClaims.Infrastructure.Messaging.Producers;
using Microsoft.EntityFrameworkCore;

namespace HealthcareClaims.Worker;

public class OutboxDispatcher : BackgroundService
{
    private static readonly TimeSpan PollingInterval =
        TimeSpan.FromSeconds(2);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ClaimEventProducer _producer;
    private readonly ILogger<OutboxDispatcher> _logger;

    public OutboxDispatcher(
        IServiceScopeFactory scopeFactory,
        ClaimEventProducer producer,
        ILogger<OutboxDispatcher> logger)
    {
        _scopeFactory = scopeFactory;
        _producer = producer;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox dispatcher started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider
                    .GetRequiredService<ClaimsDbContext>();

                var message = await context.OutboxMessages
                    .Where(x => x.PublishedAtUtc == null)
                    .OrderBy(x => x.OccurredAtUtc)
                    .FirstOrDefaultAsync(stoppingToken);

                if (message == null)
                {
                    await Task.Delay(
                        PollingInterval,
                        stoppingToken);
                    continue;
                }

                var publishFailed = false;

                try
                {
                    await _producer.PublishAsync(
                        message.Topic,
                        message.Id.ToString(),
                        message.Payload,
                        stoppingToken);

                    message.PublishedAtUtc = DateTime.UtcNow;
                    message.LastError = null;
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    publishFailed = true;
                    message.RetryCount++;
                    message.LastError = ex.Message;

                    _logger.LogError(
                        ex,
                        "Failed to publish outbox message {MessageId}.",
                        message.Id);
                }

                await context.SaveChangesAsync(stoppingToken);

                if (publishFailed)
                {
                    await Task.Delay(
                        PollingInterval,
                        stoppingToken);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Outbox dispatcher encountered an error.");

                await Task.Delay(
                    PollingInterval,
                    stoppingToken);
            }
        }
    }
}
