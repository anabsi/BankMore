using ContaCorrente.Application.Commands;
using ContaCorrente.Application.Services;
using ContaCorrente.Domain.Entities;
using ContaCorrente.Domain.Enums;
using ContaCorrente.Domain.Exceptions;
using ContaCorrente.Domain.Interfaces;
using ContaCorrente.Domain.Services;
using MediatR;

namespace ContaCorrente.Application.Handlers;

public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IContaCorrenteRepository _repository;
    private readonly IJwtService _jwtService;

    public LoginHandler(IContaCorrenteRepository repository, IJwtService jwtService)
    {
        _repository = repository;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        ContaCorrenteEntity? conta = null;

        // Tenta identificar se é CPF ou número da conta
        if (int.TryParse(request.Identificacao, out int numeroConta))
        {
            conta = await _repository.ObterPorNumeroAsync(numeroConta);
        }
        else
        {
            var cpfLimpo = CpfValidator.Limpar(request.Identificacao);
            conta = await _repository.ObterPorCpfAsync(cpfLimpo);
        }

        if (conta == null || !conta.ValidarSenha(request.Senha))
        {
            throw new DomainException("Credenciais inválidas", TipoErro.USER_UNAUTHORIZED);
        }

        var token = _jwtService.GerarToken(conta.IdContaCorrente, conta.Numero);

        return new LoginResponse { Token = token };
    }
}
