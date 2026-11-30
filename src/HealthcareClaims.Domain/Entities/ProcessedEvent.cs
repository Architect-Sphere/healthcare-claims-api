namespace HealthcareClaims.Domain.Entities;

public class ProcessedEvent
{
    public Guid Id { get; set; }

    public string EventType { get; set; } = string.Empty;

    public DateTime ProcessedAtUtc { get; set; }
        = DateTime.UtcNow;
}