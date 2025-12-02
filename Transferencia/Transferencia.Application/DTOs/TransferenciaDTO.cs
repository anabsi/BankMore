using Transferencia.Domain.Entities;
using Transferencia.Domain.Enums;

namespace Transferencia.Application.DTOs;

public class TransferenciaDTO
{
    public string IdTransferencia { get; set; } = default!;
    public string IdRequisicao { get; set; } = default!;
    public string IdContaOrigem { get; set; } = default!;
    public string IdContaDestino { get; set; } = default!;
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public StatusTransferencia Status { get; set; }

    public static TransferenciaDTO FromEntity(TransferenciaEntity e) =>
        new()
        {
            IdTransferencia = e.IdTransferencia,
            IdRequisicao = e.IdRequisicao,
            IdContaOrigem = e.IdContaOrigem,
            IdContaDestino = e.IdContaDestino,
            Valor = e.Valor,
            Data = e.Data,
            Status = e.Status
        };
}
