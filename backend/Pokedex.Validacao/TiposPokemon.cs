namespace Pokedex.Validacao;

/// <summary>Tipos de Pokémon aceitos pela regra de validação.</summary>
public static class TiposPokemon
{
    public static readonly IReadOnlyList<string> Validos = new[]
    {
        "Normal", "Fogo", "Água", "Grama", "Elétrico", "Gelo", "Lutador", "Venenoso",
        "Terra", "Voador", "Psíquico", "Inseto", "Pedra", "Fantasma", "Dragão",
        "Sombrio", "Aço", "Fada"
    };
}
