namespace ContaCorrente.Domain.Entities;

public class IdempotenciaEntity
{
    public string ChaveIdempotencia { get; set; } = string.Empty;
    public string Requisicao { get; set; } = string.Empty;
    public string Resultado { get; set; } = string.Empty;

    public IdempotenciaEntity() { }

    public IdempotenciaEntity(string chaveIdempotencia, string requisicao, string resultado)
    {
        ChaveIdempotencia = chaveIdempotencia;
        Requisicao = requisicao;
        Resultado = resultado;
    }
}
