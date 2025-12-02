using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Tarifas.Domain.Interfaces;
using Tarifas.Domain.Entities;

namespace Tarifas.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ITarifaRepository _repo;
    private readonly IConfiguration _config;
    private IConsumer<Null, string>? _consumer;
    private IProducer<Null, string>? _producer;

    public Worker(ILogger<Worker> logger, ITarifaRepository repo, IConfiguration config)
    {
        _logger = logger;
        _repo = repo;
        _config = config;
    }

    public override Task StartAsync(CancellationToken cancellationToken)
    {
        var bootstrap = _config["Kafka:BootstrapServers"] ?? "kafka:9092";

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = bootstrap,
            GroupId = "tarifas-worker-consumer",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = bootstrap
        };

        _consumer = new ConsumerBuilder<Null, string>(consumerConfig).Build();
        _producer = new ProducerBuilder<Null, string>(producerConfig).Build();

        _consumer.Subscribe("transferencias.realizadas");

        _logger.LogInformation("Worker iniciado. Consumindo transferencias.realizadas...");

        return base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var result = _consumer!.Consume(stoppingToken);
            if (result?.Message == null)
                continue;

            var json = result.Message.Value;
            var evento = JsonSerializer.Deserialize<TransferenciaRealizadaEvent>(json);

            if (evento == null)
                continue;

            _logger.LogInformation("Recebida transferência {IdReq}. Tarifando conta {ContaOrigem}", evento.IdRequisicao, evento.IdContaCorrenteOrigem);

            // valor configurado
            var valorTarifa = decimal.Parse(_config["Tarifas:ValorTarifa"] ?? "2");

            // registrar tarifa
            var tarifa = new TarifaEntity(
                Guid.NewGuid().ToString(),
                evento.IdContaCorrenteOrigem,
                valorTarifa,
                DateTime.UtcNow
            );

            await _repo.CriarAsync(tarifa);

            // publicar nova mensagem de tarifação realizada
            await _producer!.ProduceAsync("tarifas.realizadas", new Message<Null, string>
            {
                Value = JsonSerializer.Serialize(new
                {
                    tarifa.IdContaCorrente,
                    tarifa.Valor,
                    tarifa.Data
                })
            });
        }
    }
}

public class TransferenciaRealizadaEvent
{
    public string IdRequisicao { get; set; } = "";
    public string IdContaCorrenteOrigem { get; set; } = "";
    public int NumeroContaDestino { get; set; }
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
}
