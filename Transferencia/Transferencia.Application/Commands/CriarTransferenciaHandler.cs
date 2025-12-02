using MediatR;
using Microsoft.Extensions.Logging;
using Transferencia.Application.Services;
using Transferencia.Domain.Entities;
using Transferencia.Domain.Enums;
using Transferencia.Domain.Interfaces;

namespace Transferencia.Application.Commands;

public class CriarTransferenciaHandler : IRequestHandler<CriarTransferenciaCommand>
{
    private readonly ITransferenciaRepository _repo;
    private readonly IContaCorrenteClient _contaClient;
    private readonly IKafkaProducerService _kafka;
    private readonly ILogger<CriarTransferenciaHandler> _logger;

    public CriarTransferenciaHandler(
        ITransferenciaRepository repo,
        IContaCorrenteClient contaClient,
        IKafkaProducerService kafka,
        ILogger<CriarTransferenciaHandler> logger)
    {
        _repo = repo;
        _contaClient = contaClient;
        _kafka = kafka;
        _logger = logger;
    }

    public async Task Handle(CriarTransferenciaCommand request, CancellationToken cancellationToken)
    {
        // 1️⃣ IDEMPOTÊNCIA — Se já existe transferência concluída → retorna sucesso
        var existente = await _repo.ObterPorIdRequisicaoAsync(request.IdRequisicao);

        if (existente is not null && existente.Status == StatusTransferencia.Concluida)
        {
            _logger.LogInformation("Transferência {IdReq} já processada anteriormente.", request.IdRequisicao);
            return; // 204
        }

        // 2️⃣ Criar entidade se for primeira execução
        var transferencia = existente ?? TransferenciaEntity.CriarNova(
            request.IdRequisicao,
            request.IdContaOrigemLogada,
            request.NumeroContaDestino.ToString(),
            request.Valor
        );

        // salvar no banco caso seja nova execução
        if (existente is null)
            await _repo.CriarAsync(transferencia);

        var debitoRealizado = false;

        try
        {
            // 3️⃣ Débito conta origem
            await _contaClient.EfetuarDebitoAsync(
                valor: request.Valor,
                idRequisicao: request.IdRequisicao + "-D",
                jwtToken: request.JwtToken
            );

            debitoRealizado = true;

            // 4️⃣ Crédito conta destino
            await _contaClient.EfetuarCreditoAsync(
                numeroContaDestino: request.NumeroContaDestino,
                valor: request.Valor,
                idRequisicao: request.IdRequisicao + "-C",
                jwtToken: request.JwtToken
            );

            // 5️⃣ Atualiza status
            transferencia.MarcarConcluida();
            await _repo.AtualizarStatusAsync(transferencia.IdTransferencia, transferencia.Status);

            // 6️⃣ Publica evento Kafka
            await _kafka.PublishAsync("transferencias.realizadas", new
            {
                request.IdRequisicao,
                IdContaCorrenteOrigem = request.IdContaOrigemLogada,
                NumeroContaDestino = request.NumeroContaDestino,
                request.Valor,
                Data = DateTime.UtcNow
            }, cancellationToken);

            return;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar transferência {IdReq}.", request.IdRequisicao);

            // 7️⃣ Tentativa de estorno (somente se o débito já ocorreu)
            if (debitoRealizado)
            {
                try
                {
                    await _contaClient.EfetuarCreditoAsync(
                        numeroContaDestino: int.Parse(request.IdContaOrigemLogada),
                        valor: request.Valor,
                        idRequisicao: request.IdRequisicao + "-ESTORNO",
                        jwtToken: request.JwtToken
                    );

                    transferencia.MarcarEstornada();
                }
                catch (Exception estornoEx)
                {
                    _logger.LogError(estornoEx, "Falha ao estornar débito da transferência {IdReq}.", request.IdRequisicao);
                    transferencia.MarcarFalha();
                }
            }
            else
            {
                transferencia.MarcarFalha();
            }

            await _repo.AtualizarStatusAsync(transferencia.IdTransferencia, transferencia.Status);
            throw;
        }
    }
}
