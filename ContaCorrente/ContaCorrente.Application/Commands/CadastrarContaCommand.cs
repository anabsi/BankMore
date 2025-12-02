using MediatR;

namespace ContaCorrente.Application.Commands;

public class CadastrarContaCommand : IRequest<CadastrarContaResponse>
{
    public string Cpf { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

public class CadastrarContaResponse
{
    public int NumeroConta { get; set; }
}
