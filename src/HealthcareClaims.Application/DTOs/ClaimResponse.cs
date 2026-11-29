namespace HealthcareClaims.Application.DTOs;

public class ClaimResponse
{
    public Guid Id { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public string MemberId { get; set; } = string.Empty;

    public string ProviderId { get; set; } = string.Empty;

    public decimal ClaimAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; }
}