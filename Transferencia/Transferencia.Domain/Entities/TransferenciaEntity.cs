using Transferencia.Domain.Enums;

namespace Transferencia.Domain.Entities;

public class TransferenciaEntity
{
    public string IdTransferencia { get; }
    public string IdRequisicao { get; }
    public string IdContaOrigem { get; }
    public string IdContaDestino { get; }
    public decimal Valor { get; }
    public DateTime Data { get; }
    public StatusTransferencia Status { get; private set; }

    public TransferenciaEntity(
        string idTransferencia,
        string idRequisicao,
        string idContaOrigem,
        string idContaDestino,
        decimal valor,
        DateTime data,
        StatusTransferencia status)
    {
        IdTransferencia = idTransferencia;
        IdRequisicao = idRequisicao;
        IdContaOrigem = idContaOrigem;
        IdContaDestino = idContaDestino;
        Valor = valor;
        Data = data;
        Status = status;
    }

    public static TransferenciaEntity CriarNova(
        string idRequisicao,
        string idContaOrigem,
        string idContaDestino,
        decimal valor)
        => new(
            Guid.NewGuid().ToString(),
            idRequisicao,
            idContaOrigem,
            idContaDestino,
            valor,
            DateTime.UtcNow,
            StatusTransferencia.Pendente);

    public void MarcarConcluida() => Status = StatusTransferencia.Concluida;
    public void MarcarEstornada() => Status = StatusTransferencia.Estornada;
    public void MarcarFalha() => Status = StatusTransferencia.Falha;
}
