namespace HealthcareClaims.Infrastructure.Messaging;

public class KafkaSettings
{
    public string BootstrapServers { get; set; } =
        "localhost:9092";
}