using Transferencia.Domain.Entities;
using Transferencia.Domain.Enums;

namespace Transferencia.Domain.Interfaces;

public interface ITransferenciaRepository
{
    Task<TransferenciaEntity?> ObterPorIdRequisicaoAsync(string idRequisicao);
    Task CriarAsync(TransferenciaEntity transferencia);
    Task AtualizarStatusAsync(string idTransferencia, StatusTransferencia status);
}
