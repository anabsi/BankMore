namespace Transferencia.Application.Services;

public interface IContaCorrenteClient
{
    Task EfetuarDebitoAsync(decimal valor, string idRequisicao, string jwtToken);
    Task EfetuarCreditoAsync(int numeroContaDestino, decimal valor, string idRequisicao, string jwtToken);
}
