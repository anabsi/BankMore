namespace ContaCorrente.Domain.Entities;

public class ContaCorrenteEntity
{
    public string IdContaCorrente { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string Nome { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public string Senha { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;

    // 🔥 Estes dois campos estavam faltando!
    public string Cpf { get; set; } = string.Empty;
    public decimal Saldo { get; set; } = 0m;

    public ContaCorrenteEntity() { }

    public ContaCorrenteEntity(string nome, string senha)
    {
        IdContaCorrente = Guid.NewGuid().ToString();
        Nome = nome;
        Ativo = true;
        Salt = GerarSalt();
        Senha = HashSenha(senha, Salt);
    }

    public bool ValidarSenha(string senha)
    {
        return Senha == HashSenha(senha, Salt);
    }

    public void Inativar()
    {
        Ativo = false;
    }

    private static string GerarSalt()
    {
        var bytes = new byte[32];
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }

    private static string HashSenha(string senha, string salt)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var senhaComSalt = senha + salt;
        var bytes = System.Text.Encoding.UTF8.GetBytes(senhaComSalt);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
