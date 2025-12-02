using ContaCorrente.Domain.Entities;
using ContaCorrente.Domain.Interfaces;
using Dapper;
using Microsoft.Data.Sqlite;

namespace ContaCorrente.Infrastructure.Repositories;

public class ContaCorrenteRepository : IContaCorrenteRepository
{
    private readonly string _connectionString;

    public ContaCorrenteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<ContaCorrenteEntity?> ObterPorIdAsync(string idContaCorrente)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "SELECT * FROM contacorrente WHERE idcontacorrente = @Id";
        var result = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new { Id = idContaCorrente });

        if (result == null) return null;

        return new ContaCorrenteEntity
        {
            IdContaCorrente = result.idcontacorrente,
            Numero = Convert.ToInt32(result.numero),
            Nome = result.nome,
            Ativo = result.ativo == 1,
            Senha = result.senha,
            Salt = result.salt
        };
    }

    public async Task<ContaCorrenteEntity?> ObterPorNumeroAsync(int numero)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "SELECT * FROM contacorrente WHERE numero = @Numero";
        var result = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new { Numero = numero });

        if (result == null) return null;

        return new ContaCorrenteEntity
        {
            IdContaCorrente = result.idcontacorrente,
            Numero = Convert.ToInt32(result.numero),
            Nome = result.nome,
            Ativo = result.ativo == 1,
            Senha = result.senha,
            Salt = result.salt
        };
    }

    public async Task<ContaCorrenteEntity?> ObterPorCpfAsync(string cpf)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"SELECT cc.* FROM contacorrente cc 
                   INNER JOIN cpf_conta cpc ON cc.idcontacorrente = cpc.idcontacorrente 
                   WHERE cpc.cpf = @Cpf";
        var result = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new { Cpf = cpf });

        if (result == null) return null;

        return new ContaCorrenteEntity
        {
            IdContaCorrente = result.idcontacorrente,
            Numero = Convert.ToInt32(result.numero),
            Nome = result.nome,
            Ativo = result.ativo == 1,
            Senha = result.senha,
            Salt = result.salt
        };
    }

    //public async Task<int> CriarAsync(ContaCorrenteEntity contaCorrente, string cpf)
    //{
    //    using var connection = new SqliteConnection(_connectionString);
    //    await connection.OpenAsync();
    //    using var transaction = connection.BeginTransaction();

    //    try
    //    {
    //        // Gera número da conta sequencial
    //        var sqlMaxNumero = "SELECT COALESCE(MAX(numero), 0) + 1 FROM contacorrente";
    //        var numeroConta = await connection.ExecuteScalarAsync<int>(sqlMaxNumero, transaction: transaction);

    //        var sqlInsertConta = @"INSERT INTO contacorrente 
    //            (idcontacorrente, numero, nome, ativo, senha, salt, cpf, saldo) 
    //            VALUES (@IdContaCorrente, @Numero, @Nome, @Ativo, @Senha, @Salt, @Cpf, @Saldo)";


    //        await connection.ExecuteAsync(sqlInsertConta, new
    //        {
    //            IdContaCorrente = contaCorrente.IdContaCorrente,
    //            Numero = numeroConta,
    //            Nome = contaCorrente.Nome,
    //            Ativo = contaCorrente.Ativo ? 1 : 0,
    //            Senha = contaCorrente.Senha,
    //            Salt = contaCorrente.Salt,
    //            cpf = cpf
    //        }, transaction);

    //        // Cria tabela de CPF se não existir e insere
    //        var sqlCreateCpfTable = @"CREATE TABLE IF NOT EXISTS cpf_conta (
    //            cpf TEXT PRIMARY KEY,
    //            idcontacorrente TEXT NOT NULL,
    //            FOREIGN KEY(idcontacorrente) REFERENCES contacorrente(idcontacorrente)
    //        )";
    //        await connection.ExecuteAsync(sqlCreateCpfTable, transaction: transaction);

    //        var sqlInsertCpf = "INSERT INTO cpf_conta (cpf, idcontacorrente) VALUES (@Cpf, @IdContaCorrente)";
    //        await connection.ExecuteAsync(sqlInsertCpf, new { Cpf = cpf, IdContaCorrente = contaCorrente.IdContaCorrente }, transaction);

    //        transaction.Commit();
    //        return numeroConta;
    //    }
    //    catch
    //    {
    //        transaction.Rollback();
    //        throw;
    //    }
    //}
    public async Task<int> CriarAsync(ContaCorrenteEntity contaCorrente, string cpf)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            // Gera número da conta sequencial
            var sqlMaxNumero = "SELECT COALESCE(MAX(numero), 0) + 1 FROM contacorrente";
            var numeroConta = await connection.ExecuteScalarAsync<int>(sqlMaxNumero, transaction: transaction);

            // INSERT INCLUINDO CPF E SALDO
            var sqlInsertConta = @"INSERT INTO contacorrente 
            (idcontacorrente, numero, nome, ativo, senha, salt, cpf, saldo) 
            VALUES (@IdContaCorrente, @Numero, @Nome, @Ativo, @Senha, @Salt, @Cpf, @Saldo)";

            await connection.ExecuteAsync(sqlInsertConta, new
            {
                IdContaCorrente = contaCorrente.IdContaCorrente,
                Numero = numeroConta,
                Nome = contaCorrente.Nome,
                Ativo = contaCorrente.Ativo ? 1 : 0,
                Senha = contaCorrente.Senha,
                Salt = contaCorrente.Salt,
                Cpf = cpf,                  // ADICIONADO
                Saldo = contaCorrente.Saldo // ADICIONADO
            }, transaction);

            // CPF -> conta
            var sqlInsertCpf = "INSERT INTO cpf_conta (cpf, idcontacorrente) VALUES (@Cpf, @IdContaCorrente)";
            await connection.ExecuteAsync(sqlInsertCpf, new { Cpf = cpf, IdContaCorrente = contaCorrente.IdContaCorrente }, transaction);

            transaction.Commit();
            return numeroConta;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task AtualizarAsync(ContaCorrenteEntity contaCorrente)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"UPDATE contacorrente 
                   SET nome = @Nome, ativo = @Ativo, senha = @Senha, salt = @Salt 
                   WHERE idcontacorrente = @IdContaCorrente";

        await connection.ExecuteAsync(sql, new
        {
            Nome = contaCorrente.Nome,
            Ativo = contaCorrente.Ativo ? 1 : 0,
            Senha = contaCorrente.Senha,
            Salt = contaCorrente.Salt,
            IdContaCorrente = contaCorrente.IdContaCorrente
        });
    }

    public async Task<decimal> ObterSaldoAsync(string idContaCorrente)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"SELECT 
                       COALESCE(SUM(CASE WHEN tipomovimento = 'C' THEN valor ELSE 0 END), 0) -
                       COALESCE(SUM(CASE WHEN tipomovimento = 'D' THEN valor ELSE 0 END), 0) as Saldo
                   FROM movimento 
                   WHERE idcontacorrente = @IdContaCorrente";

        var saldo = await connection.ExecuteScalarAsync<decimal>(sql, new { IdContaCorrente = idContaCorrente });
        return saldo;
    }
}
