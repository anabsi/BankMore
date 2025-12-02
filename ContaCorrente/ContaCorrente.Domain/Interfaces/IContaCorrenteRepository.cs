using ContaCorrente.Domain.Entities;

namespace ContaCorrente.Domain.Interfaces;

public interface IContaCorrenteRepository
{
    Task<ContaCorrenteEntity?> ObterPorIdAsync(string idContaCorrente);
    Task<ContaCorrenteEntity?> ObterPorNumeroAsync(int numero);
    Task<ContaCorrenteEntity?> ObterPorCpfAsync(string cpf);
    Task<int> CriarAsync(ContaCorrenteEntity contaCorrente, string cpf);
    Task AtualizarAsync(ContaCorrenteEntity contaCorrente);
    Task<decimal> ObterSaldoAsync(string idContaCorrente);
}
