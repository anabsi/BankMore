using ContaCorrente.Application.Commands;
using ContaCorrente.Domain.Enums;
using ContaCorrente.Domain.Exceptions;
using ContaCorrente.Domain.Interfaces;
using MediatR;

namespace ContaCorrente.Application.Handlers;

public class InativarContaHandler : IRequestHandler<InativarContaCommand, Unit>
{
    private readonly IContaCorrenteRepository _repository;

    public InativarContaHandler(IContaCorrenteRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(InativarContaCommand request, CancellationToken cancellationToken)
    {
        // Conta SEMPRE vem do token
        var conta = await _repository.ObterPorIdAsync(request.IdContaCorrenteLogada);

        if (conta == null)
            throw new DomainException("Conta corrente não encontrada", TipoErro.INVALID_ACCOUNT);

        if (!conta.Ativo)
            throw new DomainException("Conta corrente já está inativa", TipoErro.INACTIVE_ACCOUNT);

        // Validação da senha
        if (!conta.ValidarSenha(request.Senha))
            throw new DomainException("Senha inválida", TipoErro.USER_UNAUTHORIZED);

        // Inativar
        conta.Inativar();
        await _repository.AtualizarAsync(conta);

        return Unit.Value;
    }
}
