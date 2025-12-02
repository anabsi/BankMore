using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using Transferencia.Application.Services;

namespace Transferencia.Infrastructure;

public class ContaCorrenteClient : IContaCorrenteClient
{
    private readonly HttpClient _httpClient;

    public ContaCorrenteClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(
            configuration["ContaCorrenteApi:BaseUrl"] ?? "http://conta-corrente-api:8080");
    }

    public async Task EfetuarDebitoAsync(decimal valor, string idRequisicao, string jwtToken)
    {
        var body = new
        {
            TipoMovimento = 'D',
            Valor = valor,
            IdRequisicao = idRequisicao
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/ContaCorrente/movimentar");
        req.Content = JsonContent.Create(body);
        req.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwtToken);

        var resp = await _httpClient.SendAsync(req);
        resp.EnsureSuccessStatusCode();
    }

    public async Task EfetuarCreditoAsync(int numeroContaDestino, decimal valor, string idRequisicao, string jwtToken)
    {
        var body = new
        {
            TipoMovimento = 'C',
            Valor = valor,
            IdRequisicao = idRequisicao,
            NumeroConta = numeroContaDestino
        };

        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/ContaCorrente/movimentar");
        req.Content = JsonContent.Create(body);
        req.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwtToken);

        var resp = await _httpClient.SendAsync(req);
        resp.EnsureSuccessStatusCode();
    }
}
