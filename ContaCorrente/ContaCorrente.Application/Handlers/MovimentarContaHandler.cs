using ContaCorrente.Application.Commands;
using ContaCorrente.Application.Services;
using ContaCorrente.Domain.Entities;
using ContaCorrente.Domain.Enums;
using ContaCorrente.Domain.Exceptions;
using ContaCorrente.Domain.Interfaces;
using MediatR;
using System.Text.Json;

namespace ContaCorrente.Application.Handlers;

public class MovimentarContaHandler : IRequestHandler<MovimentarContaCommand, Unit>
{
    private readonly IContaCorrenteRepository _contaRepository;
    private readonly IMovimentoRepository _movimentoRepository;
    private readonly IIdempotenciaRepository _idempotenciaRepository;
    private readonly IKafkaProducerService _kafka;

    public MovimentarContaHandler(
        IContaCorrenteRepository contaRepository,
        IMovimentoRepository movimentoRepository,
        IIdempotenciaRepository idempotenciaRepository,
        IKafkaProducerService kafka)
    {
        _contaRepository = contaRepository;
        _movimentoRepository = movimentoRepository;
        _idempotenciaRepository = idempotenciaRepository;
        _kafka = kafka;
    }

    public async Task<Unit> Handle(MovimentarContaCommand request, CancellationToken cancellationToken)
    {
        // Verifica idempotência
        var idempotenciaExistente = await _idempotenciaRepository.ObterPorChaveAsync(request.IdRequisicao);
        if (idempotenciaExistente != null)
        {
            return Unit.Value;
        }

        // Determina a conta alvo
        string idContaAlvo;
        if (!string.IsNullOrEmpty(request.IdContaCorrente))
        {
            idContaAlvo = request.IdContaCorrente;
        }
        else if (request.NumeroConta.HasValue)
        {
            var conta = await _contaRepository.ObterPorNumeroAsync(request.NumeroConta.Value);
            if (conta == null)
                throw new DomainException("Conta corrente não encontrada", TipoErro.INVALID_ACCOUNT);
            idContaAlvo = conta.IdContaCorrente;
        }
        else
        {
            idContaAlvo = request.IdContaCorrenteLogada;
        }

        // Validações
        var contaAlvo = await _contaRepository.ObterPorIdAsync(idContaAlvo);
        if (contaAlvo == null)
            throw new DomainException("Conta corrente não encontrada", TipoErro.INVALID_ACCOUNT);

        if (!contaAlvo.Ativo)
            throw new DomainException("Conta corrente inativa", TipoErro.INACTIVE_ACCOUNT);

        if (request.Valor <= 0)
            throw new DomainException("Valor deve ser positivo", TipoErro.INVALID_VALUE);

        if (request.TipoMovimento != 'C' && request.TipoMovimento != 'D')
            throw new DomainException("Tipo de movimento inválido", TipoErro.INVALID_TYPE);

        // Apenas crédito permitido para conta diferente do usuário logado
        if (idContaAlvo != request.IdContaCorrenteLogada && request.TipoMovimento != 'C')
            throw new DomainException("Apenas créditos são permitidos para outras contas", TipoErro.INVALID_TYPE);

        // Cria movimento
        var movimento = new MovimentoEntity(idContaAlvo, request.TipoMovimento, request.Valor);
        await _movimentoRepository.CriarAsync(movimento);

        // Publica no Kafka
        await _kafka.PublishAsync("movimentacao.realizada", new
        {
            IdConta = idContaAlvo,
            Tipo = request.TipoMovimento,
            Valor = request.Valor,
            Data = DateTime.UtcNow
        });

        // Registra idempotência
        var idempotencia = new IdempotenciaEntity(
            request.IdRequisicao,
            JsonSerializer.Serialize(request),
            "SUCCESS"
        );
        await _idempotenciaRepository.CriarAsync(idempotencia);

        return Unit.Value;
    }
}
