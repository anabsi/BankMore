using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Tarifas.Worker;

var builder = Host.CreateApplicationBuilder(args);

// Logs estruturados
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Registro do HostedService
builder.Services.AddHostedService<Worker>();

var app = builder.Build();
app.Run();
