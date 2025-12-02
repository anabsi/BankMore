using ContaCorrente.Domain.Services;
using Xunit;

namespace ContaCorrente.Tests;

public class CpfValidatorTests
{
    [Theory]
    [InlineData("12345678909", true)]  // CPF válido
    [InlineData("11144477735", true)]  // CPF válido
    [InlineData("12345678900", false)] // CPF inválido
    [InlineData("11111111111", false)] // CPF com todos dígitos iguais
    [InlineData("123456789", false)]   // CPF com menos de 11 dígitos
    [InlineData("", false)]            // CPF vazio
    [InlineData(null, false)]          // CPF nulo
    public void Validar_DeveRetornarResultadoEsperado(string cpf, bool esperado)
    {
        // Act
        var resultado = CpfValidator.Validar(cpf);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Theory]
    [InlineData("123.456.789-09", "12345678909")]
    [InlineData("111.444.777-35", "11144477735")]
    [InlineData("12345678909", "12345678909")]
    public void Limpar_DeveRemoverFormatacao(string cpfFormatado, string esperado)
    {
        // Act
        var resultado = CpfValidator.Limpar(cpfFormatado);

        // Assert
        Assert.Equal(esperado, resultado);
    }
}
