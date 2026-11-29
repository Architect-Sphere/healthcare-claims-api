using HealthcareClaims.Domain.Enums;

namespace HealthcareClaims.Domain.Entities;

public class Claim
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string ClaimNumber { get; set; } = string.Empty;

    public string MemberId { get; set; } = string.Empty;

    public string ProviderId { get; set; } = string.Empty;

    public decimal ClaimAmount { get; set; }

    public string DiagnosisCode { get; set; } = string.Empty;

    public ClaimStatus Status { get; set; }
        = ClaimStatus.Submitted;

    public DateTime SubmittedAtUtc { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }

    public string? RejectionReason { get; set; }
}