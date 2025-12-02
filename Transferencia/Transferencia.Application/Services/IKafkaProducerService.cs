namespace Transferencia.Application.Services;

public interface IKafkaProducerService
{
    Task PublishAsync(string topic, object message, CancellationToken cancellationToken = default);
}
