using MediatR;

namespace ContaCorrente.Application.Commands;

public class InativarContaCommand : IRequest<Unit>
{
    public required string Senha { get; set; }

    // Preenchido pelo Controller via JWT
    public required string IdContaCorrenteLogada { get; set; }
}
