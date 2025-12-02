using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using Transferencia.Application.Services;

namespace Transferencia.Infrastructure;

public class KafkaProducerService : IKafkaProducerService, IDisposable
{
    private readonly IProducer<Null, string> _producer;

    public KafkaProducerService(IConfiguration configuration)
    {
        var bootstrapServers = configuration["Kafka:BootstrapServers"] ?? "kafka:9092";

        var config = new ProducerConfig
        {
            BootstrapServers = bootstrapServers
        };

        _producer = new ProducerBuilder<Null, string>(config).Build();
    }

    public async Task PublishAsync(string topic, object message, CancellationToken cancellationToken = default)
    {
        // serializa o payload como JSON
        var payload = JsonSerializer.Serialize(message);

        await _producer.ProduceAsync(topic, new Message<Null, string>
        {
            Value = payload
        }, cancellationToken);

        // não precisa Flush a cada mensagem; o Dispose já dá flush ao finalizar
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(5));
        _producer.Dispose();
    }
}
