using System.Security.Claims;
using System.Text.Json;
using HealthcareClaims.Application.DTOs;
using HealthcareClaims.Application.DTOs.Events;
using HealthcareClaims.Domain.Entities;
using HealthcareClaims.Domain.Enums;
using HealthcareClaims.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Claim = HealthcareClaims.Domain.Entities.Claim;

namespace HealthcareClaims.Infrastructure.Security;

public class ClaimsWorkflowService
{
    private readonly ClaimsDbContext _context;
    private readonly IDistributedCache _cache;

    public ClaimsWorkflowService(
        ClaimsDbContext context,
        IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<bool> ReviewAsync(
        Guid claimId,
        ReviewClaimRequest request,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var claim = await _context.Claims
            .FirstOrDefaultAsync(
                x => x.Id == claimId,
                cancellationToken);

        if (claim == null)
            return false;

        if (claim.Status != ClaimStatus.UnderReview)
        {
            throw new InvalidOperationException(
                "Only claims under review can be approved or rejected.");
        }

        var reviewer = principal.Identity?.Name ?? "Unknown";

        claim.Status = ClaimStatus.Approved;
        claim.UpdatedAtUtc = DateTime.UtcNow;

        var audit = new AuditLog
        {
            EntityId = claim.Id,
            EntityType = "Claim",
            Action = "Approved",
            PerformedBy = reviewer,
            CreatedAtUtc = DateTime.UtcNow
        };

        var eventMessage = CreateEvent(
            claim,
            "ClaimApproved",
            reviewer);

        await _context.AuditLogs.AddAsync(
            audit,
            cancellationToken);

        await _context.OutboxMessages.AddAsync(
            eventMessage,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        await _cache.RemoveAsync(
            "claims:all",
            cancellationToken);

        return true;
    }

    public async Task<bool> RejectAsync(
        Guid claimId,
        RejectClaimRequest request,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var claim = await _context.Claims
            .FirstOrDefaultAsync(
                x => x.Id == claimId,
                cancellationToken);

        if (claim == null)
            return false;

        if (claim.Status != ClaimStatus.UnderReview)
        {
            throw new InvalidOperationException(
                "Only claims under review can be approved or rejected.");
        }

        var reviewer = principal.Identity?.Name ?? "Unknown";

        claim.Status = ClaimStatus.Rejected;

        claim.RejectionReason = request.RejectionReason;

        claim.UpdatedAtUtc = DateTime.UtcNow;

        var audit = new AuditLog
        {
            EntityId = claim.Id,
            EntityType = "Claim",
            Action = "Rejected",
            PerformedBy = reviewer,
            CreatedAtUtc = DateTime.UtcNow
        };

        var eventMessage = CreateEvent(
            claim,
            "ClaimRejected",
            reviewer);

        await _context.AuditLogs.AddAsync(
            audit,
            cancellationToken);

        await _context.OutboxMessages.AddAsync(
            eventMessage,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        await _cache.RemoveAsync(
            "claims:all",
            cancellationToken);

        return true;
    }

    private static OutboxMessage CreateEvent(
        Claim claim,
        string eventType,
        string performedBy)
    {
        var claimEvent = new ClaimEvent
        {
            EventId = Guid.NewGuid(),
            ClaimId = claim.Id,
            ClaimNumber = claim.ClaimNumber,
            EventType = eventType,
            PerformedBy = performedBy,
            OccurredAtUtc = DateTime.UtcNow
        };

        return new OutboxMessage
        {
            Id = claimEvent.EventId,
            EventType = eventType,
            Topic = "claims.reviewed",
            Payload = JsonSerializer.Serialize(claimEvent),
            OccurredAtUtc = claimEvent.OccurredAtUtc
        };
    }
}