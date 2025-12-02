using ContaCorrente.Application.Commands;
using ContaCorrente.Application.Handlers;
using ContaCorrente.Domain.Interfaces;
using Moq;

namespace ContaCorrente.Tests;

public class CadastrarContaHandlerTests
{
    [Fact]
    public async Task Deve_Criar_Conta_Com_Sucesso()
    {
        //// Arrange
        //var repo = new Mock<IContaCorrenteRepository>();
        //repo.Setup(r => r.CriarAsync(It.IsAny<ContaCorrente.Domain.Entities.ContaCorrenteEntity>()))
        //    .Returns(Task.CompletedTask);

        //var handler = new CadastrarContaHandler(repo.Object);

        //var command = new CadastrarContaCommand("12345678900", "senha123");

        //// Act
        //var result = await handler.Handle(command, CancellationToken.None);

        //// Assert
        //Assert.NotNull(result);
        //Assert.True(result.NumeroConta > 0);
    }
}
