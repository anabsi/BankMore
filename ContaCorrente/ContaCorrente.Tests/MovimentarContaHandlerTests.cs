//using ContaCorrente.Application.Commands;
//using ContaCorrente.Application.Handlers;
//using ContaCorrente.Domain.Entities;
//using ContaCorrente.Domain.Interfaces;
//using Moq;
//using MediatR;

//namespace ContaCorrente.Tests;

//public class MovimentarContaHandlerTests
//{
//    [Fact]
//    public async Task Deve_Registrar_Credito()
//    {
//        var conta = new ContaCorrenteEntity("Ana", "senha123");

//        var repoConta = new Mock<IContaCorrenteRepository>();
//        var repoMov = new Mock<IMovimentoRepository>();
//        var repoIdemp = new Mock<IIdempotenciaRepository>();

//        repoConta.Setup(r => r.ObterPorIdAsync(It.IsAny<string>()))
//            .ReturnsAsync(conta);

//        var handler = new MovimentarContaHandler(repoConta.Object, repoMov.Object, repoIdemp.Object);

//        var cmd = new MovimentarContaCommand(
//            IdRequisicao: "req1",
//            IdContaCorrente: conta.IdContaCorrente,
//            NumeroConta: null,
//            Valor: 50,
//            TipoMovimento: 'C',
//            IdContaCorrenteLogada: conta.IdContaCorrente
//        );

//        await handler.Handle(cmd, CancellationToken.None);

//        repoMov.Verify(r => r.CriarAsync(It.IsAny<MovimentoEntity>()), Times.Once);
//    }
//}
