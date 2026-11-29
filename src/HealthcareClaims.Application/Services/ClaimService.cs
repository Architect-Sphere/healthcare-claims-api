using HealthcareClaims.Application.DTOs;
using HealthcareClaims.Application.Interfaces;
using HealthcareClaims.Domain.Entities;
using HealthcareClaims.Domain.Enums;

namespace HealthcareClaims.Application.Services;

public class ClaimService
{
    private readonly IClaimRepository _repository;

    public ClaimService(IClaimRepository repository)
    {
        _repository = repository;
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

        await _repository.AddAsync(claim, cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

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

    public async Task<List<ClaimResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var claims = await _repository.GetAllAsync(cancellationToken);

        return claims.Select(claim => new ClaimResponse
        {
            Id = claim.Id,
            ClaimNumber = claim.ClaimNumber,
            MemberId = claim.MemberId,
            ProviderId = claim.ProviderId,
            ClaimAmount = claim.ClaimAmount,
            Status = claim.Status.ToString(),
            SubmittedAtUtc = claim.SubmittedAtUtc
        }).ToList();
    }
}