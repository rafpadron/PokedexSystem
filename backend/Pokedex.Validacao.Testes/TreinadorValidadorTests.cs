using Pokedex.Validacao;
using Xunit;

namespace Pokedex.Validacao.Testes;

public class TreinadorValidadorTests
{
    [Fact]
    public void Validar_TreinadorValido_RetornaValido()
    {
        // Arrange
        var nome = "Ash Ketchum"; var email = "ash@pokedex.com";

        // Act
        var resultado = TreinadorValidador.Validar(nome, email, 10);

        // Assert
        Assert.True(resultado.EhValido);
    }

    [Theory]
    [InlineData("semarroba")]
    [InlineData("a@b")]
    [InlineData("@pokedex.com")]
    [InlineData("")]
    public void Validar_EmailInvalido_RetornaErroDeEmail(string email)
    {
        // Arrange (email vem do InlineData)

        // Act
        var resultado = TreinadorValidador.Validar("Ash Ketchum", email, 12);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains(resultado.Erros, e => e.Contains("email"));
    }

    [Fact]
    public void Validar_IdadeMenorQueMinimo_RetornaErroDeIdade()
    {
        // Arrange
        var idade = 9;

        // Act
        var resultado = TreinadorValidador.Validar("Ash Ketchum", "ash@pokedex.com", idade);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains(resultado.Erros, e => e.Contains("idade"));
    }

    [Fact]
    public void Validar_NomeVazio_RetornaErroDeNome()
    {
        // Arrange
        string? nome = null;

        // Act
        var resultado = TreinadorValidador.Validar(nome, "ash@pokedex.com", 12);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains(resultado.Erros, e => e.Contains("nome"));
    }
}
