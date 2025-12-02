using Microsoft.AspNetCore.Mvc;
using Tarifas.Domain.Interfaces;

namespace Tarifas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TarifasController : ControllerBase
{
    private readonly ITarifaRepository _repo;

    public TarifasController(ITarifaRepository repo)
    {
        _repo = repo;
    }

    /// <summary>
    /// Lista todas as tarifas aplicadas (histórico completo).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tarifas = await _repo.ObterTodasAsync();
        return Ok(tarifas);
    }

    /// <summary>
    /// Lista o histórico de tarifas de uma conta específica.
    /// </summary>
    [HttpGet("conta/{idConta}")]
    public async Task<IActionResult> GetByConta(string idConta)
    {
        var tarifas = await _repo.ObterPorContaAsync(idConta);
        return Ok(tarifas);
    }

    /// <summary>
    /// Lista o histórico de tarifas em um período.
    /// </summary>
    [HttpGet("periodo")]
    public async Task<IActionResult> GetByPeriodo(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
    {
        if (inicio > fim)
            return BadRequest("Data inicial deve ser menor ou igual à data final.");

        var tarifas = await _repo.ObterPorPeriodoAsync(inicio, fim);
        return Ok(tarifas);
    }

    /// <summary>
    /// Lista o histórico de tarifas de uma conta em um período.
    /// </summary>
    [HttpGet("conta/{idConta}/periodo")]
    public async Task<IActionResult> GetByContaEPeriodo(
        string idConta,
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
    {
        if (inicio > fim)
            return BadRequest("Data inicial deve ser menor ou igual à data final.");

        var tarifas = await _repo.ObterPorContaEPeriodoAsync(idConta, inicio, fim);
        return Ok(tarifas);
    }
}
