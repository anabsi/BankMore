using ContaCorrente.Application.Queries;
using ContaCorrente.Domain.Enums;
using ContaCorrente.Domain.Exceptions;
using ContaCorrente.Domain.Interfaces;
using MediatR;

namespace ContaCorrente.Application.Handlers;

public class ConsultarSaldoHandler : IRequestHandler<ConsultarSaldoQuery, ConsultarSaldoResponse>
{
    private readonly IContaCorrenteRepository _repository;

    public ConsultarSaldoHandler(IContaCorrenteRepository repository)
    {
        _repository = repository;
    }

    public async Task<ConsultarSaldoResponse> Handle(ConsultarSaldoQuery request, CancellationToken cancellationToken)
    {
        var conta = await _repository.ObterPorIdAsync(request.IdContaCorrente);
        
        if (conta == null)
            throw new DomainException("Conta corrente não encontrada", TipoErro.INVALID_ACCOUNT);

        if (!conta.Ativo)
            throw new DomainException("Conta corrente inativa", TipoErro.INACTIVE_ACCOUNT);

        var saldo = await _repository.ObterSaldoAsync(request.IdContaCorrente);

        return new ConsultarSaldoResponse
        {
            NumeroConta = conta.Numero,
            NomeTitular = conta.Nome,
            DataHoraConsulta = DateTime.Now,
            Saldo = saldo
        };
    }
}
