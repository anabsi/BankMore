using Tarifas.Domain.Entities;

namespace Tarifas.Domain.Interfaces;

public interface ITarifaRepository
{
    Task CriarAsync(TarifaEntity tarifa);
    Task<IEnumerable<TarifaEntity>> ObterTodasAsync();

    Task<IEnumerable<TarifaEntity>> ObterPorContaAsync(string idConta);
    Task<IEnumerable<TarifaEntity>> ObterPorPeriodoAsync(DateTime inicio, DateTime fim);
    Task<IEnumerable<TarifaEntity>> ObterPorContaEPeriodoAsync(string idConta, DateTime inicio, DateTime fim);
}
