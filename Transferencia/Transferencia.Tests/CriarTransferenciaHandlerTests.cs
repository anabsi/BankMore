//using Microsoft.Extensions.Logging;
//using Transferencia.Application.Commands;
//using Transferencia.Application.Services;
//using Transferencia.Domain.Entities;
//using Transferencia.Domain.Interfaces;

//public class CriarTransferenciaHandlerTests
//{
//    private readonly Mock<ITransferenciaRepository> _repo = new();
//    private readonly Mock<IContaCorrenteClient> _conta = new();
//    private readonly Mock<IKafkaProducerService> _kafka = new();
//    private readonly Mock<ILogger<CriarTransferenciaHandler>> _logger = new();

//    [Fact]
//    public async Task Deve_Retornar_Sucesso_Quando_Transferencia_Ja_Processada()
//    {
//        // Arrange
//        var handler = new CriarTransferenciaHandler(
//            _repo.Object, _conta.Object, _kafka.Object, _logger.Object);

//        var existente = new TransferenciaEntity(
//            "REQ-1", "1", "2", 10m);
//        existente.MarcarConcluida();

//        _repo.Setup(r => r.ObterPorIdRequisicaoAsync("REQ-1"))
//             .ReturnsAsync(existente);

//        var cmd = new CriarTransferenciaCommand(
//            "REQ-1", "1", 2, 10, "JWT");

//        // Act
//        await handler.Handle(cmd, CancellationToken.None);

//        // Assert
//        _conta.Verify(x => x.EfetuarDebitoAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
//        _conta.Verify(x => x.EfetuarCreditoAsync(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
//    }
//}
