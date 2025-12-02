using Microsoft.Data.Sqlite;
using Tarifas.Domain.Interfaces;
using Tarifas.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// String de conexão igual à do worker
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=/app/data/tarifas.db";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar repositório
builder.Services.AddScoped<ITarifaRepository>(_ =>
    new TarifaRepository(connectionString));

var app = builder.Build();

// Criar tabela no SQLite caso não exista
InitializeDatabase(connectionString);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();


// ---------------------------
// Função de inicialização do BD
// ---------------------------
static void InitializeDatabase(string connectionString)
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var sql = @"
        CREATE TABLE IF NOT EXISTS tarifas (
            idtarifa TEXT PRIMARY KEY,
            idcontacorrente TEXT NOT NULL,
            valor REAL NOT NULL,
            data TEXT NOT NULL
        );
    ";

    using var cmd = connection.CreateCommand();
    cmd.CommandText = sql;
    cmd.ExecuteNonQuery();
}
