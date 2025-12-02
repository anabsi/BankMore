namespace ContaCorrente.Domain.Entities;

public class MovimentoEntity
{
    public string IdMovimento { get; set; } = string.Empty;
    public string IdContaCorrente { get; set; } = string.Empty;
    public string DataMovimento { get; set; } = string.Empty;
    public char TipoMovimento { get; set; }
    public decimal Valor { get; set; }

    public MovimentoEntity() { }

    public MovimentoEntity(string idContaCorrente, char tipoMovimento, decimal valor)
    {
        IdMovimento = Guid.NewGuid().ToString();
        IdContaCorrente = idContaCorrente;
        DataMovimento = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        TipoMovimento = tipoMovimento;
        Valor = valor;
    }

    public bool ValidarTipo()
    {
        return TipoMovimento == 'C' || TipoMovimento == 'D';
    }

    public bool ValidarValor()
    {
        return Valor > 0;
    }
}
