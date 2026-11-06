using Pokedex.Validacao;
using Xunit;

namespace Pokedex.Validacao.Testes;

public class EquipeValidadorTests
{
    [Fact]
    public void ValidarCaptura_TimeComCincoPokemon_PermiteCapturar()
    {
        // Arrange
        var quantidadeAtual = 5;

        // Act
        var resultado = EquipeValidador.ValidarCaptura(quantidadeAtual);

        // Assert
        Assert.True(resultado.EhValido);
    }

    [Fact]
    public void ValidarCaptura_TimeCompleto_RetornaErro()
    {
        // Arrange
        var quantidadeAtual = EquipeValidador.LimiteEquipe;

        // Act
        var resultado = EquipeValidador.ValidarCaptura(quantidadeAtual);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains(resultado.Erros, e => e.Contains("completo"));
    }
}
