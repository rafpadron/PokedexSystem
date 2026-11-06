using Pokedex.Validacao;
using Xunit;

namespace Pokedex.Validacao.Testes;

public class PokemonValidadorTests
{
    [Fact]
    public void Validar_PokemonValido_RetornaValido()
    {
        // Arrange
        var nome = "Pikachu"; var especie = "Pikachu"; var tipo = "Elétrico";

        // Act
        var resultado = PokemonValidador.Validar(nome, especie, tipo, 25, 100, 55, 40);

        // Assert
        Assert.True(resultado.EhValido);
        Assert.Empty(resultado.Erros);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public void Validar_Nivel_RespeitaLimites(int nivel, bool esperadoValido)
    {
        // Arrange (nível é o único valor que varia)

        // Act
        var resultado = PokemonValidador.Validar("Pikachu", "Pikachu", "Elétrico", nivel, 100, 55, 40);

        // Assert
        Assert.Equal(esperadoValido, resultado.EhValido);
    }

    [Fact]
    public void Validar_NomeVazio_RetornaErroDeNome()
    {
        // Arrange
        var nome = "   ";

        // Act
        var resultado = PokemonValidador.Validar(nome, "Pikachu", "Elétrico", 25, 100, 55, 40);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains(resultado.Erros, e => e.Contains("nome"));
    }

    [Fact]
    public void Validar_NomeMuitoLongo_RetornaErro()
    {
        // Arrange
        var nome = new string('A', 21);

        // Act
        var resultado = PokemonValidador.Validar(nome, "Pikachu", "Elétrico", 25, 100, 55, 40);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains(resultado.Erros, e => e.Contains("entre 2 e 20"));
    }

    [Fact]
    public void Validar_TipoInexistente_RetornaErroDeTipo()
    {
        // Arrange
        var tipo = "Cristal";

        // Act
        var resultado = PokemonValidador.Validar("Pikachu", "Pikachu", tipo, 25, 100, 55, 40);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains(resultado.Erros, e => e.Contains("tipo"));
    }

    [Fact]
    public void Validar_TipoComCaixaDiferente_EhAceito()
    {
        // Arrange
        var tipo = "fogo";

        // Act
        var resultado = PokemonValidador.Validar("Charmander", "Charmander", tipo, 10, 80, 52, 43);

        // Assert
        Assert.True(resultado.EhValido);
    }

    [Fact]
    public void Validar_HpZero_RetornaErroDeHp()
    {
        // Arrange
        var hp = 0;

        // Act
        var resultado = PokemonValidador.Validar("Pikachu", "Pikachu", "Elétrico", 25, hp, 55, 40);

        // Assert
        Assert.False(resultado.EhValido);
        Assert.Contains(resultado.Erros, e => e.Contains("HP"));
    }

    [Fact]
    public void Validar_VariosCamposInvalidos_RetornaTodosOsErros()
    {
        // Arrange (nome vazio, nível 0 e ataque 0)

        // Act
        var resultado = PokemonValidador.Validar("", "Pikachu", "Elétrico", 0, 100, 0, 40);

        // Assert
        Assert.Equal(3, resultado.Erros.Count);
    }
}
