using ContaCorrente.Application.Handlers;
using ContaCorrente.Application.Services;
using ContaCorrente.Domain.Interfaces;
using ContaCorrente.Infrastructure.Repositories;
using ContaCorrente.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configuração de conexão com banco de dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=/app/data/bankmore.db";

// Configuração JWT
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "BankMore-Secret-Key-2025-Minimum-32-Characters-Required";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "BankMore";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "BankMore-API";

// Adicionar serviços ao container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configurar Swagger com autenticação JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BankMore - API Conta Corrente",
        Version = "v1",
        Description = "API para gerenciamento de contas correntes com autenticação JWT"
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

// Configurar autenticação JWT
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

// Registrar MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CadastrarContaHandler).Assembly));

// Registrar repositórios
builder.Services.AddScoped<IContaCorrenteRepository>(provider => new ContaCorrenteRepository(connectionString));
builder.Services.AddScoped<IMovimentoRepository>(provider => new MovimentoRepository(connectionString));
builder.Services.AddScoped<IIdempotenciaRepository>(provider => new IdempotenciaRepository(connectionString));

// Registrar serviços
builder.Services.AddScoped<IJwtService>(provider => new JwtService(jwtSecret, jwtIssuer, jwtAudience));

// 🔥 REGISTRO DO KAFKA PRODUCER
builder.Services.AddSingleton<IKafkaProducerService, KafkaProducerService>();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Inicializar banco de dados
InitializeDatabase(connectionString);

// Configure o pipeline HTTP
if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "BankMore API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

static void InitializeDatabase(string connectionString)
{
    using var connection = new Microsoft.Data.Sqlite.SqliteConnection(connectionString);
    connection.Open();

    var createTablesSql = @"
        CREATE TABLE IF NOT EXISTS contacorrente (
            idcontacorrente TEXT PRIMARY KEY,
            numero INTEGER NOT NULL UNIQUE,
            nome TEXT NOT NULL,
            ativo INTEGER NOT NULL DEFAULT 1,
            senha TEXT NOT NULL,
            salt TEXT NOT NULL,
            cpf TEXT NOT NULL,
            saldo REAL NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS movimento (
            idmovimento TEXT PRIMARY KEY,
            idcontacorrente TEXT NOT NULL,
            datamovimento TEXT NOT NULL,
            tipomovimento TEXT NOT NULL,
            valor REAL NOT NULL,
            CHECK (tipomovimento IN ('C','D')),
            FOREIGN KEY(idcontacorrente) REFERENCES contacorrente(idcontacorrente)
        );

        CREATE TABLE IF NOT EXISTS idempotencia (
            chave_idempotencia TEXT PRIMARY KEY,
            requisicao TEXT,
            resultado TEXT
        );
    ";

    using var command = connection.CreateCommand();
    command.CommandText = createTablesSql;
    command.ExecuteNonQuery();
}
