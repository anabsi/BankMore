using MediatR;

namespace ContaCorrente.Application.Commands;

public class MovimentarContaCommand : IRequest<Unit>
{
    public string IdRequisicao { get; set; } = string.Empty;
    public string? IdContaCorrente { get; set; }
    public int? NumeroConta { get; set; }
    public char TipoMovimento { get; set; }
    public decimal Valor { get; set; }
    public string IdContaCorrenteLogada { get; set; } = string.Empty;
}
