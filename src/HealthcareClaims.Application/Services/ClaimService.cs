using System.Text.Json;
using HealthcareClaims.Application.DTOs;
using HealthcareClaims.Application.DTOs.Events;
using HealthcareClaims.Application.Interfaces;
using HealthcareClaims.Domain.Entities;
using HealthcareClaims.Domain.Enums;
using Microsoft.Extensions.Caching.Distributed;

namespace HealthcareClaims.Application.Services;

public class ClaimService
{
    private readonly IClaimRepository _repository;
    private readonly IDistributedCache _cache;

    private const string ClaimsCacheKey = "claims:all";

    public ClaimService(
        IClaimRepository repository,
        IDistributedCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<ClaimResponse> CreateAsync(
        CreateClaimRequest request,
        CancellationToken cancellationToken)
    {
        var claim = new Claim
        {
            Id = Guid.NewGuid(),
            ClaimNumber = $"CLM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..25],
            MemberId = request.MemberId,
            ProviderId = request.ProviderId,
            ClaimAmount = request.ClaimAmount,
            DiagnosisCode = request.DiagnosisCode,
            Status = ClaimStatus.Submitted,
            SubmittedAtUtc = DateTime.UtcNow
        };

        var claimEvent = new ClaimEvent
        {
            EventId = Guid.NewGuid(),
            ClaimId = claim.Id,
            ClaimNumber = claim.ClaimNumber,
            EventType = "ClaimSubmitted",
            PerformedBy = claim.ProviderId,
            OccurredAtUtc = DateTime.UtcNow
        };

        var outboxMessage = new OutboxMessage
        {
            Id = claimEvent.EventId,
            EventType = claimEvent.EventType,
            Topic = "claims.submitted",
            Payload = JsonSerializer.Serialize(claimEvent),
            OccurredAtUtc = claimEvent.OccurredAtUtc
        };

        await _repository.AddClaimWithOutboxAsync(
            claim,
            outboxMessage,
            cancellationToken);

        await InvalidateCacheAsync(cancellationToken);

        return MapToResponse(claim);
    }

    public async Task<List<ClaimResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var cachedData = await _cache.GetStringAsync(
            ClaimsCacheKey,
            cancellationToken);

        if (cachedData != null)
        {
            return JsonSerializer.Deserialize<List<ClaimResponse>>(
                cachedData) ?? new List<ClaimResponse>();
        }

        var claims = await _repository.GetAllAsync(cancellationToken);

        var response = claims.Select(MapToResponse).ToList();

        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow =
                TimeSpan.FromMinutes(5)
        };

        await _cache.SetStringAsync(
            ClaimsCacheKey,
            JsonSerializer.Serialize(response),
            options,
            cancellationToken);

        return response;
    }

    public Task InvalidateCacheAsync(
        CancellationToken cancellationToken)
    {
        return _cache.RemoveAsync(
            ClaimsCacheKey,
            cancellationToken);
    }

    private static ClaimResponse MapToResponse(Claim claim)
    {
        return new ClaimResponse
        {
            Id = claim.Id,
            ClaimNumber = claim.ClaimNumber,
            MemberId = claim.MemberId,
            ProviderId = claim.ProviderId,
            ClaimAmount = claim.ClaimAmount,
            Status = claim.Status.ToString(),
            SubmittedAtUtc = claim.SubmittedAtUtc
        };
    }
}