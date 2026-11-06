namespace PokedexApi.Modelos;

// Entradas (o que o front envia)
public record TreinadorEntrada(string? Nome, string? Email, int Idade);
public record PokemonEntrada(string? Apelido, string? Especie, string? Tipo, int Nivel, int Hp, int Ataque, int Defesa, int? TreinadorId);
public record LoginEntrada(string? Login, string? Senha);

// Respostas (o que a API devolve)
public record TreinadorResposta(int Id, string Nome, string Email, int Idade);
public record PokemonResposta(int Id, string Apelido, string Especie, string Tipo, int Nivel, int Hp, int Ataque, int Defesa, int TreinadorId);
public record PoderTreinadorResposta(int TreinadorId, string Nome, int QuantidadePokemons, int PoderTotal);
public record LoginResposta(string Token, DateTime ExpiraEm);
