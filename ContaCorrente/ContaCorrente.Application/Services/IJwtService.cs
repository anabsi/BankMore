namespace ContaCorrente.Application.Services;

public interface IJwtService
{
    string GerarToken(string idContaCorrente, int numeroConta);
    string? ValidarToken(string token);
}
