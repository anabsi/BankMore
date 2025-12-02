using Microsoft.Data.Sqlite;
using Transferencia.Domain.Entities;
using Transferencia.Domain.Enums;
using Transferencia.Domain.Interfaces;

namespace Transferencia.Infrastructure;

public class TransferenciaRepository : ITransferenciaRepository
{
    private readonly string _connectionString;

    public TransferenciaRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<TransferenciaEntity?> ObterPorIdRequisicaoAsync(string idRequisicao)
    {
        using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT * FROM transferencia WHERE idrequisicao = @id;
        ";
        cmd.Parameters.AddWithValue("$id", idRequisicao);

        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;

        return Map(reader);
    }

    public async Task CriarAsync(TransferenciaEntity t)
    {
        using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO transferencia
            (idtransferencia, idrequisicao, idcontaorigem, idcontadestino, valor, data, status)
            VALUES ($id, $idreq, $origem, $destino, $valor, $data, $status);
        ";

        cmd.Parameters.AddWithValue("$id", t.IdTransferencia);
        cmd.Parameters.AddWithValue("$idreq", t.IdRequisicao);
        cmd.Parameters.AddWithValue("$origem", t.IdContaOrigem);
        cmd.Parameters.AddWithValue("$destino", t.IdContaDestino);
        cmd.Parameters.AddWithValue("$valor", t.Valor);
        cmd.Parameters.AddWithValue("$data", t.Data.ToString("o"));
        cmd.Parameters.AddWithValue("$status", (int)t.Status);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task AtualizarStatusAsync(string idTransferencia, StatusTransferencia status)
    {
        using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE transferencia
            SET status = $status
            WHERE idtransferencia = $id;
        ";

        cmd.Parameters.AddWithValue("$status", (int)status);
        cmd.Parameters.AddWithValue("$id", idTransferencia);

        await cmd.ExecuteNonQueryAsync();
    }

    private static TransferenciaEntity Map(SqliteDataReader reader)
    {
        var id = reader["idtransferencia"].ToString()!;
        var idReq = reader["idrequisicao"].ToString()!;
        var idOrigem = reader["idcontaorigem"].ToString()!;
        var idDestino = reader["idcontadestino"].ToString()!;
        var valor = Convert.ToDecimal(reader["valor"]);
        var data = DateTime.Parse(reader["data"].ToString()!);
        var status = (StatusTransferencia)Convert.ToInt32(reader["status"]);

        return new TransferenciaEntity(id, idReq, idOrigem, idDestino, valor, data, status);
    }
}
