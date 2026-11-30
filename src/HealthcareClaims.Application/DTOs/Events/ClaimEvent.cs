namespace HealthcareClaims.Application.DTOs.Events;

public class ClaimEvent
{
    public Guid EventId { get; set; }

    public Guid ClaimId { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public string EventType { get; set; } = string.Empty;

    public string PerformedBy { get; set; } = string.Empty;

    public DateTime OccurredAtUtc { get; set; }
}