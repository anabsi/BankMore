using MediatR;

namespace ContaCorrente.Application.Queries;

public class ConsultarSaldoQuery : IRequest<ConsultarSaldoResponse>
{
    public string IdContaCorrente { get; set; } = string.Empty;
}

public class ConsultarSaldoResponse
{
    public int NumeroConta { get; set; }
    public string NomeTitular { get; set; } = string.Empty;
    public DateTime DataHoraConsulta { get; set; }
    public decimal Saldo { get; set; }
}
