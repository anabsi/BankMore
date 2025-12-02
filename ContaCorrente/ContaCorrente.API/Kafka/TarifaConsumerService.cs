using Confluent.Kafka;
using System.Text.Json;
using ContaCorrente.Domain.Interfaces;
using ContaCorrente.Domain.Entities;

namespace ContaCorrente.API.Kafka;

public class TarifaConsumerService : BackgroundService
{
    private readonly IConfiguration _config;
    private readonly IServiceProvider _provider;
    private IConsumer<Null, string>? _consumer;
    private readonly ILogger<TarifaConsumerService> _logger;

    public TarifaConsumerService(
        IConfiguration config,
        IServiceProvider provider,
        ILogger<TarifaConsumerService> logger)
    {
        _config = config;
        _provider = provider;
        _logger = logger;
    }

    public override Task StartAsync(CancellationToken cancellationToken)
    {
        var bootstrap = _config["Kafka:BootstrapServers"] ?? "kafka:9092";

        var config = new ConsumerConfig
        {
            BootstrapServers = bootstrap,
            GroupId = "contacorrente-tarifas-consumer",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnablePartitionEof = true,
        };

        _consumer = new ConsumerBuilder<Null, string>(config).Build();
        _consumer.Subscribe("tarifas.realizadas");

        _logger.LogInformation("TarifaConsumerService iniciado. Aguardando mensagens Kafka...");

        return base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = _consumer!.Consume(stoppingToken);

                if (result == null || result.IsPartitionEOF)
                    continue;

                if (result.Message == null)
                    continue;

                var evento = JsonSerializer.Deserialize<TarifaRealizadaEvent>(result.Message.Value);
                if (evento == null)
                    continue;

                using var scope = _provider.CreateScope();
                var movRepo = scope.ServiceProvider.GetRequiredService<IMovimentoRepository>();
                var idempRepo = scope.ServiceProvider.GetRequiredService<IIdempotenciaRepository>();

                // idempotência
                var existe = await idempRepo.ObterPorChaveAsync(evento.IdRequisicao);
                if (existe != null)
                {
                    _logger.LogWarning("Evento {IdReq} já processado (idempotência).", evento.IdRequisicao);
                    continue;
                }

                // criar movimento débito da tarifa
                var movimento = new MovimentoEntity(
                    evento.IdConta,
                    'D',
                    evento.Valor
                );
                await movRepo.CriarAsync(movimento);

                await idempRepo.CriarAsync(new IdempotenciaEntity(
                    evento.IdRequisicao,
                    result.Message.Value,
                    "SUCCESS"
                ));

                _logger.LogInformation("Tarifa processada com sucesso para conta {Conta}.", evento.IdConta);
            }
            catch (ConsumeException ex)
            {
                _logger.LogError(ex, "Erro ao consumir Kafka. Tentando novamente em 5 segundos...");
                await Task.Delay(5000, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado no processamento da tarifa.");
                await Task.Delay(3000, stoppingToken);
            }
        }
    }
}

public class TarifaRealizadaEvent
{
    public string IdRequisicao { get; set; } = Guid.NewGuid().ToString();
    public string IdConta { get; set; } = "";
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
}
