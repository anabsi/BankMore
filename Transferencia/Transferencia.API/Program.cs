using System.Text;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Data.Sqlite;
using Microsoft.OpenApi.Models;
using Transferencia.Application.Commands;
using Transferencia.Application.Services;
using Transferencia.Domain.Interfaces;
using Transferencia.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// conex�o SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=/app/data/transferencia.db";

// JWT (igual ContaCorrente)
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "BankMore-Secret-Key-2025-Minimum-32-Characters-Required";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "BankMore";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "BankMore-API";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configurar Swagger com autenticação JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BankMore - API Transferência",
        Version = "v1",
        Description = "API para gerenciamento de transferências entre contas com autenticação JWT"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header usando o esquema Bearer. Exemplo: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Auth JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CriarTransferenciaCommand).Assembly));

// Reposit�rio
builder.Services.AddScoped<ITransferenciaRepository>(_ =>
    new TransferenciaRepository(connectionString));

// HttpClient para ContaCorrente
builder.Services.AddHttpClient<IContaCorrenteClient, ContaCorrenteClient>();

// Kafka producer
builder.Services.AddSingleton<IKafkaProducerService, KafkaProducerService>();

var app = builder.Build();

// criar tabela transferencia se n�o existir
InitializeDatabase(connectionString);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

static void InitializeDatabase(string connectionString)
{
    using var conn = new SqliteConnection(connectionString);
    conn.Open();

    var sql = @"
        CREATE TABLE IF NOT EXISTS transferencia (
            idtransferencia TEXT PRIMARY KEY,
            idrequisicao TEXT NOT NULL UNIQUE,
            idcontaorigem TEXT NOT NULL,
            idcontadestino TEXT NOT NULL,
            valor REAL NOT NULL,
            data TEXT NOT NULL,
            status INTEGER NOT NULL
        );
    ";

    using var cmd = conn.CreateCommand();
    cmd.CommandText = sql;
    cmd.ExecuteNonQuery();
}