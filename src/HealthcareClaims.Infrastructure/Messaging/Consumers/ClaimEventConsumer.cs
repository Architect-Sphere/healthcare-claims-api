using Confluent.Kafka;
using HealthcareClaims.Application.DTOs.Events;
using HealthcareClaims.Domain.Entities;
using HealthcareClaims.Domain.Enums;
using HealthcareClaims.Infrastructure.Data;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace HealthcareClaims.Infrastructure.Messaging.Consumers;

public class ClaimEventConsumer
{
    private readonly ClaimsDbContext _context;

    private readonly ILogger<ClaimEventConsumer> _logger;
    private readonly IDistributedCache _cache;

    public ClaimEventConsumer(
        ClaimsDbContext context,
        ILogger<ClaimEventConsumer> logger,
        IDistributedCache cache)
    {
        _context = context;
        _logger = logger;
        _cache = cache;
    }

    public async Task ProcessAsync(
        string payload,
        CancellationToken cancellationToken)
    {
        var claimEvent = JsonSerializer.Deserialize<ClaimEvent>(
            payload);

        if (claimEvent == null)
        {
            throw new InvalidOperationException(
                "Invalid claim event payload.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var alreadyProcessed = await _context.ProcessedEvents
            .AnyAsync(
                x => x.Id == claimEvent.EventId,
                cancellationToken);

        if (alreadyProcessed)
        {
            await transaction.CommitAsync(cancellationToken);
            await _cache.RemoveAsync(
                "claims:all",
                cancellationToken);

            _logger.LogInformation(
                "Event {EventId} was already processed.",
                claimEvent.EventId);

            return;
        }

        if (claimEvent.EventType != "ClaimSubmitted")
        {
            throw new InvalidOperationException(
                $"Unsupported event type: {claimEvent.EventType}");
        }

        var claim = await _context.Claims
            .FirstOrDefaultAsync(
                x => x.Id == claimEvent.ClaimId,
                cancellationToken);

        if (claim == null)
        {
            throw new InvalidOperationException(
                $"Claim {claimEvent.ClaimId} was not found.");
        }

        if (claim.Status == ClaimStatus.Submitted)
        {
            claim.Status = ClaimStatus.UnderReview;
            claim.UpdatedAtUtc = DateTime.UtcNow;

            await _context.AuditLogs.AddAsync(
                new AuditLog
                {
                    EntityId = claim.Id,
                    EntityType = "Claim",
                    Action = "MovedToUnderReview",
                    PerformedBy = "ClaimsBackgroundWorker",
                    CreatedAtUtc = DateTime.UtcNow
                },
                cancellationToken);
        }

        await _context.ProcessedEvents.AddAsync(
            new ProcessedEvent
            {
                Id = claimEvent.EventId,
                EventType = claimEvent.EventType,
                ProcessedAtUtc = DateTime.UtcNow
            },
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        await _cache.RemoveAsync(
            "claims:all",
            cancellationToken);

        _logger.LogInformation(
            "Successfully processed claim event {EventId}",
            claimEvent.EventId);
    }
}