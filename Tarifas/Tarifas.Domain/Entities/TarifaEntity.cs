namespace Tarifas.Domain.Entities;

public class TarifaEntity
{
    public string IdTarifa { get; set; }
    public string IdContaCorrente { get; set; }
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }

    public TarifaEntity(string idTarifa, string idContaCorrente, decimal valor, DateTime data)
    {
        IdTarifa = idTarifa;
        IdContaCorrente = idContaCorrente;
        Valor = valor;
        Data = data;
    }
}
