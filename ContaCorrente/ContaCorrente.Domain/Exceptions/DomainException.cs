using ContaCorrente.Domain.Enums;

namespace ContaCorrente.Domain.Exceptions;

public class DomainException : Exception
{
    public TipoErro TipoErro { get; }

    public DomainException(string mensagem, TipoErro uSER_UNAUTHORIZED)
    : base(mensagem)
    {
        TipoErro = TipoErro.GENERIC_ERROR;
    }

    public DomainException(string? message) : base(message)
    {
    }
}
