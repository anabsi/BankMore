using ContaCorrente.Application.Commands;
using ContaCorrente.Domain.Entities;
using ContaCorrente.Domain.Enums;
using ContaCorrente.Domain.Exceptions;
using ContaCorrente.Domain.Interfaces;
using ContaCorrente.Domain.Services;
using MediatR;

namespace ContaCorrente.Application.Handlers;

public class CadastrarContaHandler : IRequestHandler<CadastrarContaCommand, CadastrarContaResponse>
{
    private readonly IContaCorrenteRepository _repository;

    public CadastrarContaHandler(IContaCorrenteRepository repository)
    {
        _repository = repository;
    }

    public async Task<CadastrarContaResponse> Handle(CadastrarContaCommand request, CancellationToken cancellationToken)
    {
        if (!CpfValidator.Validar(request.Cpf))
            throw new DomainException("CPF inválido", TipoErro.INVALID_DOCUMENT);

        // Limpa CPF (só números)
        var cpfLimpo = CpfValidator.Limpar(request.Cpf);

        // Cria entidade corretamente
        var conta = new ContaCorrenteEntity(request.Nome, request.Senha)
        {
            Cpf = cpfLimpo,     // <-- agora preenche!
            Saldo = 0m          // <-- saldo inicial, se quiser mudar depois OK
        };

        // Salva no banco
        var numeroConta = await _repository.CriarAsync(conta, cpfLimpo);

        return new CadastrarContaResponse
        {
            NumeroConta = numeroConta
        };
    }

}
