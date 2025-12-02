using MediatR;

namespace Transferencia.Application.Commands;

public class CriarTransferenciaCommand : IRequest
{
    public string IdRequisicao { get; set; } = default!;
    public int NumeroContaDestino { get; set; }
    public decimal Valor { get; set; }

    // preenchidos pelo controller
    public string IdContaOrigemLogada { get; set; } = default!;
    public string JwtToken { get; set; } = default!;
}
