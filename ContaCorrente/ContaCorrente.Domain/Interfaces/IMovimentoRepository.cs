using ContaCorrente.Domain.Entities;

namespace ContaCorrente.Domain.Interfaces;

public interface IMovimentoRepository
{
    Task CriarAsync(MovimentoEntity movimento);
    Task<List<MovimentoEntity>> ObterPorContaAsync(string idContaCorrente);
}
