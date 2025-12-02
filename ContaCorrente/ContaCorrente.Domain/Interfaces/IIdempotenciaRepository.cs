using ContaCorrente.Domain.Entities;

namespace ContaCorrente.Domain.Interfaces;

public interface IIdempotenciaRepository
{
    Task<IdempotenciaEntity?> ObterPorChaveAsync(string chave);
    Task CriarAsync(IdempotenciaEntity idempotencia);
}
