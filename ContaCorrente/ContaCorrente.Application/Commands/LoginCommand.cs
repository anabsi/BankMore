using MediatR;

namespace ContaCorrente.Application.Commands;

public class LoginCommand : IRequest<LoginResponse>
{
    public string Identificacao { get; set; } = string.Empty; // CPF ou número da conta
    public string Senha { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
}
