using Microsoft.Data.Sqlite;
using Tarifas.Domain.Entities;
using Tarifas.Domain.Interfaces;

namespace Tarifas.Infrastructure.Repositories;

public class TarifaRepository : ITarifaRepository
{
    private readonly string _conn;

    public TarifaRepository(string connectionString)
    {
        _conn = connectionString;
    }

    public async Task CriarAsync(TarifaEntity tarifa)
    {
        using var conn = new SqliteConnection(_conn);
        await conn.OpenAsync();

        var sql = @"
            INSERT INTO tarifas (id, idconta, valor, data)
            VALUES (@id, @conta, @valor, @data);
        ";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;

        cmd.Parameters.AddWithValue("@id", tarifa.IdTarifa);
        cmd.Parameters.AddWithValue("@conta", tarifa.IdContaCorrente);
        cmd.Parameters.AddWithValue("@valor", tarifa.Valor);
        cmd.Parameters.AddWithValue("@data", tarifa.Data);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<IEnumerable<TarifaEntity>> ObterTodasAsync()
    {
        var lista = new List<TarifaEntity>();

        using var conn = new SqliteConnection(_conn);
        await conn.OpenAsync();

        var sql = "SELECT id, idconta, valor, data FROM tarifas;";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new TarifaEntity(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetDecimal(2),
                reader.GetDateTime(3)
            ));
        }

        return lista;
    }

    public async Task<IEnumerable<TarifaEntity>> ObterPorContaAsync(string idConta)
    {
        var lista = new List<TarifaEntity>();

        using var conn = new SqliteConnection(_conn);
        await conn.OpenAsync();

        var sql = @"
            SELECT id, idconta, valor, data
            FROM tarifas
            WHERE idconta = @conta;
        ";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@conta", idConta);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new TarifaEntity(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetDecimal(2),
                reader.GetDateTime(3)
            ));
        }

        return lista;
    }

    public async Task<IEnumerable<TarifaEntity>> ObterPorPeriodoAsync(DateTime inicio, DateTime fim)
    {
        var lista = new List<TarifaEntity>();

        using var conn = new SqliteConnection(_conn);
        await conn.OpenAsync();

        var sql = @"
            SELECT id, idconta, valor, data
            FROM tarifas
            WHERE data BETWEEN @inicio AND @fim;
        ";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@inicio", inicio);
        cmd.Parameters.AddWithValue("@fim", fim);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new TarifaEntity(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetDecimal(2),
                reader.GetDateTime(3)
            ));
        }

        return lista;
    }

    public async Task<IEnumerable<TarifaEntity>> ObterPorContaEPeriodoAsync(string idConta, DateTime inicio, DateTime fim)
    {
        var lista = new List<TarifaEntity>();

        using var conn = new SqliteConnection(_conn);
        await conn.OpenAsync();

        var sql = @"
            SELECT id, idconta, valor, data
            FROM tarifas
            WHERE idconta = @conta
            AND data BETWEEN @inicio AND @fim;
        ";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;

        cmd.Parameters.AddWithValue("@conta", idConta);
        cmd.Parameters.AddWithValue("@inicio", inicio);
        cmd.Parameters.AddWithValue("@fim", fim);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new TarifaEntity(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetDecimal(2),
                reader.GetDateTime(3)
            ));
        }

        return lista;
    }
}
