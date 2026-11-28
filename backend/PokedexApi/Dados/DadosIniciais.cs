using PokedexApi.Modelos;
using PokedexApi.Services;

namespace PokedexApi.Dados;

/// <summary>Seed: usuário padrão + dados de exemplo (só roda se o banco estiver vazio).</summary>
public static class DadosIniciais
{
    public const string LoginPadrao = "ash";
    public const string SenhaPadrao = "pikachu123";

    public static void Popular(PokedexContext ctx)
    {
        var usuarioPadrao = ctx.Usuarios.FirstOrDefault(u => u.Login == LoginPadrao);
        if (usuarioPadrao is null && !ctx.Usuarios.Any())
        {
            usuarioPadrao = new Usuario { Login = LoginPadrao, SenhaHash = SenhaHasher.Gerar(SenhaPadrao) };
            ctx.Usuarios.Add(usuarioPadrao);
        }

        // Os dados de exemplo pertencem ao usuário padrão
        if (usuarioPadrao is not null && !ctx.Treinadores.Any())
        {
            var ash = new Treinador { Nome = "Ash Ketchum", Email = "ash@pokedex.com", Idade = 10, Usuario = usuarioPadrao };
            var misty = new Treinador { Nome = "Misty", Email = "misty@pokedex.com", Idade = 10, Usuario = usuarioPadrao };
            var brock = new Treinador { Nome = "Brock", Email = "brock@pokedex.com", Idade = 15, Usuario = usuarioPadrao };

            ash.Pokemons.Add(new Pokemon { Apelido = "Pika", Especie = "Pikachu", Tipo = "Elétrico", Nivel = 25, Hp = 100, Ataque = 55, Defesa = 40 });
            ash.Pokemons.Add(new Pokemon { Apelido = "Chama", Especie = "Charmander", Tipo = "Fogo", Nivel = 12, Hp = 80, Ataque = 52, Defesa = 43 });
            ash.Pokemons.Add(new Pokemon { Apelido = "Bulba", Especie = "Bulbasaur", Tipo = "Grama", Nivel = 14, Hp = 90, Ataque = 49, Defesa = 49 });
            misty.Pokemons.Add(new Pokemon { Apelido = "Estrela", Especie = "Staryu", Tipo = "Água", Nivel = 18, Hp = 85, Ataque = 45, Defesa = 55 });
            misty.Pokemons.Add(new Pokemon { Apelido = "Patinho", Especie = "Psyduck", Tipo = "Água", Nivel = 16, Hp = 95, Ataque = 52, Defesa = 48 });
            brock.Pokemons.Add(new Pokemon { Apelido = "Rochoso", Especie = "Onix", Tipo = "Pedra", Nivel = 22, Hp = 120, Ataque = 45, Defesa = 160 });
            brock.Pokemons.Add(new Pokemon { Apelido = "Pedrinha", Especie = "Geodude", Tipo = "Pedra", Nivel = 15, Hp = 90, Ataque = 80, Defesa = 100 });

            ctx.Treinadores.AddRange(ash, misty, brock);
        }

        ctx.SaveChanges();
    }
}
