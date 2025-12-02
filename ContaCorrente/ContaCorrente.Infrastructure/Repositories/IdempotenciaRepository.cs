using ContaCorrente.Domain.Entities;
using ContaCorrente.Domain.Interfaces;
using Dapper;
using Microsoft.Data.Sqlite;

namespace ContaCorrente.Infrastructure.Repositories;

public class IdempotenciaRepository : IIdempotenciaRepository
{
    private readonly string _connectionString;

    public IdempotenciaRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IdempotenciaEntity?> ObterPorChaveAsync(string chave)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "SELECT * FROM idempotencia WHERE chave_idempotencia = @Chave";
        var result = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new { Chave = chave });

        if (result == null) return null;

        return new IdempotenciaEntity
        {
            ChaveIdempotencia = result.chave_idempotencia,
            Requisicao = result.requisicao,
            Resultado = result.resultado
        };
    }

    public async Task CriarAsync(IdempotenciaEntity idempotencia)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"INSERT INTO idempotencia 
            (chave_idempotencia, requisicao, resultado) 
            VALUES (@ChaveIdempotencia, @Requisicao, @Resultado)";

        await connection.ExecuteAsync(sql, new
        {
            ChaveIdempotencia = idempotencia.ChaveIdempotencia,
            Requisicao = idempotencia.Requisicao,
            Resultado = idempotencia.Resultado
        });
    }
}
