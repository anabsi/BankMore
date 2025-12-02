using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Transferencia.Application.Commands;

namespace Transferencia.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransferenciaController : ControllerBase
{
    private readonly IMediator _mediator;

    public TransferenciaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Efetua transferência entre contas da mesma instituição.
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Transferir([FromBody] CriarTransferenciaCommand command)
    {
        var idConta = User.FindFirst("idContaCorrente")?.Value;
        if (string.IsNullOrEmpty(idConta))
            return Unauthorized("Claim idContaCorrente não encontrada no token.");

        command.IdContaOrigemLogada = idConta;

        var header = Request.Headers["Authorization"].FirstOrDefault();
        if (header is null || !header.StartsWith("Bearer "))
            return Unauthorized();

        command.JwtToken = header["Bearer ".Length..];

        await _mediator.Send(command);

        return NoContent();
    }
}
