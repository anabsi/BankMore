//using Microsoft.EntityFrameworkCore;
//using ContaCorrente.Domain.Entities;

//namespace ContaCorrente.Infrastructure.Data;

//public class AppDbContext : DbContext
//{
//    public AppDbContext(DbContextOptions<AppDbContext> options)
//        : base(options)
//    {
//    }

//    public DbSet<ContaCorrenteEntity> ContasCorrente { get; set; } = default!;
//    public DbSet<MovimentoEntity> Movimentos { get; set; } = default!;
//}
using Microsoft.EntityFrameworkCore;
using ContaCorrente.Domain.Entities;

namespace ContaCorrente.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<ContaCorrenteEntity> ContasCorrente { get; set; } = default!;
    public DbSet<MovimentoEntity> Movimentos { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ===============================
        // TABELA DE CONTAS CORRENTE
        // ===============================
        modelBuilder.Entity<ContaCorrenteEntity>(entity =>
        {
            entity.ToTable("contacorrente");

            entity.HasKey(e => e.IdContaCorrente);

            entity.Property(e => e.IdContaCorrente)
                  .HasColumnName("idcontacorrente");

            entity.Property(e => e.Numero)
                  .HasColumnName("numero");

            entity.Property(e => e.Nome)
                  .HasColumnName("nome");

            entity.Property(e => e.Ativo)
                  .HasColumnName("ativo");

            entity.Property(e => e.Senha)
                  .HasColumnName("senha");

            entity.Property(e => e.Salt)
                  .HasColumnName("salt");

            entity.Property(e => e.Cpf)
                  .HasColumnName("cpf");

            entity.Property(e => e.Saldo)
                  .HasColumnName("saldo");
        });

        // ===============================
        // TABELA DE MOVIMENTO
        // ===============================
        modelBuilder.Entity<MovimentoEntity>(entity =>
        {
            entity.ToTable("movimento");

            entity.HasKey(e => e.IdMovimento);

            entity.Property(e => e.IdMovimento)
                  .HasColumnName("idmovimento");

            entity.Property(e => e.IdContaCorrente)
                  .HasColumnName("idcontacorrente");

            entity.Property(e => e.DataMovimento)
                  .HasColumnName("datamovimento");

            entity.Property(e => e.TipoMovimento)
                  .HasColumnName("tipomovimento");

            entity.Property(e => e.Valor)
                  .HasColumnName("valor");
        });
    }
}
