namespace PokedexApi.Modelos;

public class Pokemon
{
    public int Id { get; set; }
    public string Apelido { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int Nivel { get; set; }
    public int Hp { get; set; }
    public int Ataque { get; set; }
    public int Defesa { get; set; }

    public int TreinadorId { get; set; }
    public Treinador? Treinador { get; set; }
}
