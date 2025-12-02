using ContaCorrente.Application.Commands;
using ContaCorrente.Application.Queries;
using ContaCorrente.Domain.Enums;
using ContaCorrente.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ContaCorrente.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContaCorrenteController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContaCorrenteController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Cadastra uma nova conta corrente
    /// </summary>
    /// <param name="request">Dados para cadastro da conta</param>
    /// <returns>Número da conta criada</returns>
    /// <response code="200">Conta criada com sucesso</response>
    /// <response code="400">CPF inválido</response>
    [HttpPost("cadastrar")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CadastrarContaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cadastrar([FromBody] CadastrarContaCommand request)
    {
        try
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }
        catch (DomainException ex) when (ex.TipoErro == TipoErro.INVALID_DOCUMENT)
        {
            return BadRequest(new ErrorResponse
            {
                Mensagem = ex.Message,
                Tipo = ex.TipoErro.ToString()
            });
        }
    }

    /// <summary>
    /// Realiza login na conta corrente
    /// </summary>
    /// <param name="request">Credenciais de login (CPF ou número da conta e senha)</param>
    /// <returns>Token JWT</returns>
    /// <response code="200">Login realizado com sucesso</response>
    /// <response code="401">Credenciais inválidas</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginCommand request)
    {
        try
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }
        catch (DomainException ex) when (ex.TipoErro == TipoErro.USER_UNAUTHORIZED)
        {
            return Unauthorized(new ErrorResponse
            {
                Mensagem = ex.Message,
                Tipo = ex.TipoErro.ToString()
            });
        }
    }

    /// <summary>
    /// Inativa a conta corrente
    /// </summary>
    /// <param name="request">Senha da conta</param>
    /// <returns>Sem conteúdo</returns>
    /// <response code="204">Conta inativada com sucesso</response>
    /// <response code="400">Dados inválidos</response>
    /// <response code="403">Token inválido ou expirado</response>
    [Authorize]
    [HttpPost("inativar")]
    public async Task<IActionResult> Inativar([FromBody] InativarContaCommand command)
    {
        command.IdContaCorrenteLogada = User.FindFirst("idContaCorrente")?.Value;

        await _mediator.Send(command);
        return NoContent();
    }


    /// <summary>
    /// Realiza movimentação na conta corrente (crédito ou débito)
    /// </summary>
    /// <param name="request">Dados da movimentação</param>
    /// <returns>Sem conteúdo</returns>
    /// <response code="204">Movimentação realizada com sucesso</response>
    /// <response code="400">Dados inválidos</response>
    /// <response code="403">Token inválido ou expirado</response>
    [HttpPost("movimentar")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Movimentar([FromBody] MovimentarContaRequest request)
    {
        try
        {
            var idContaCorrente = User.FindFirst("idContaCorrente")?.Value;
            if (string.IsNullOrEmpty(idContaCorrente))
                return Forbid();

            var command = new MovimentarContaCommand
            {
                IdRequisicao = request.IdRequisicao,
                NumeroConta = request.NumeroConta,
                TipoMovimento = request.TipoMovimento,
                Valor = request.Valor,
                IdContaCorrenteLogada = idContaCorrente
            };

            await _mediator.Send(command);
            return NoContent();
        }
        catch (DomainException ex)
        {
            return BadRequest(new ErrorResponse
            {
                Mensagem = ex.Message,
                Tipo = ex.TipoErro.ToString()
            });
        }
    }

    /// <summary>
    /// Consulta o saldo da conta corrente
    /// </summary>
    /// <returns>Saldo atual da conta</returns>
    /// <response code="200">Saldo consultado com sucesso</response>
    /// <response code="400">Dados inválidos</response>
    /// <response code="403">Token inválido ou expirado</response>
    [HttpGet("saldo")]
    [Authorize]
    [ProducesResponseType(typeof(ConsultarSaldoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarSaldo()
    {
        try
        {
            var idContaCorrente = User.FindFirst("idContaCorrente")?.Value;
            if (string.IsNullOrEmpty(idContaCorrente))
                return Forbid();

            var query = new ConsultarSaldoQuery { IdContaCorrente = idContaCorrente };
            var response = await _mediator.Send(query);
            return Ok(response);
        }
        catch (DomainException ex)
        {
            return BadRequest(new ErrorResponse
            {
                Mensagem = ex.Message,
                Tipo = ex.TipoErro.ToString()
            });
        }
    }
}

public class InativarContaRequest
{
    public string Senha { get; set; } = string.Empty;
}

public class MovimentarContaRequest
{
    public string IdRequisicao { get; set; } = string.Empty;
    public int? NumeroConta { get; set; }
    public char TipoMovimento { get; set; }
    public decimal Valor { get; set; }
}

public class ErrorResponse
{
    public string Mensagem { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
}
