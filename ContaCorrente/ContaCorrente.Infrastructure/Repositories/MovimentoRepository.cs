using ContaCorrente.Domain.Entities;
using ContaCorrente.Domain.Interfaces;
using Dapper;
using Microsoft.Data.Sqlite;

namespace ContaCorrente.Infrastructure.Repositories;

public class MovimentoRepository : IMovimentoRepository
{
    private readonly string _connectionString;

    public MovimentoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task CriarAsync(MovimentoEntity movimento)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"INSERT INTO movimento 
            (idmovimento, idcontacorrente, datamovimento, tipomovimento, valor) 
            VALUES (@IdMovimento, @IdContaCorrente, @DataMovimento, @TipoMovimento, @Valor)";

        await connection.ExecuteAsync(sql, new
        {
            IdMovimento = movimento.IdMovimento,
            IdContaCorrente = movimento.IdContaCorrente,
            DataMovimento = movimento.DataMovimento,
            TipoMovimento = movimento.TipoMovimento.ToString(),
            Valor = movimento.Valor
        });
    }

    public async Task<List<MovimentoEntity>> ObterPorContaAsync(string idContaCorrente)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "SELECT * FROM movimento WHERE idcontacorrente = @IdContaCorrente ORDER BY datamovimento DESC";
        var result = await connection.QueryAsync<dynamic>(sql, new { IdContaCorrente = idContaCorrente });

        return result.Select(r => new MovimentoEntity
        {
            IdMovimento = r.idmovimento,
            IdContaCorrente = r.idcontacorrente,
            DataMovimento = r.datamovimento,
            TipoMovimento = r.tipomovimento[0],
            Valor = r.valor
        }).ToList();
    }
}
