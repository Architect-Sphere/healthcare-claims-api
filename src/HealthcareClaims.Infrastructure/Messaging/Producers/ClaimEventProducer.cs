using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace HealthcareClaims.Infrastructure.Messaging.Producers;

public class ClaimEventProducer : IDisposable
{
    private readonly IProducer<string, string> _producer;

    public ClaimEventProducer(
        IOptions<KafkaSettings> settings)
    {
        var config = new ProducerConfig
        {
            BootstrapServers =
                settings.Value.BootstrapServers,

            Acks = Acks.All,

            EnableIdempotence = true,

            MessageTimeoutMs = 10000
        };

        _producer = new ProducerBuilder<string, string>(
            config).Build();
    }

    public async Task PublishAsync(
        string topic,
        string key,
        string payload,
        CancellationToken cancellationToken)
    {
        var message = new Message<string, string>
        {
            Key = key,
            Value = payload
        };

        var result = await _producer.ProduceAsync(
            topic,
            message,
            cancellationToken);

        if (result.Status == PersistenceStatus.NotPersisted)
        {
            throw new InvalidOperationException(
                "Kafka did not persist the event.");
        }
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(10));

        _producer.Dispose();
    }
}