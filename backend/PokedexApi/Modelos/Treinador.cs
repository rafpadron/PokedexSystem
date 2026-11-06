namespace PokedexApi.Modelos;

public class Treinador
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Idade { get; set; }

    // 1:N — um treinador tem vários Pokémon
    public List<Pokemon> Pokemons { get; set; } = new();
}
