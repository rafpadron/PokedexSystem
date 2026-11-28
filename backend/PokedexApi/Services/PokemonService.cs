using Microsoft.EntityFrameworkCore;
using Pokedex.Validacao;
using PokedexApi.Dados;
using PokedexApi.Excecoes;
using PokedexApi.Modelos;

namespace PokedexApi.Services;

public interface IPokemonService
{
    Task<List<PokemonResposta>> ListarAsync();
    Task<PokemonResposta> ObterAsync(int id);
    Task<PokemonResposta> CriarAsync(PokemonEntrada entrada);
    Task AtualizarAsync(int id, PokemonEntrada entrada);
    Task ExcluirAsync(int id);
}

public class PokemonService : IPokemonService
{
    private readonly PokedexContext _ctx;
    private readonly IUsuarioAtual _usuario;

    public PokemonService(PokedexContext ctx, IUsuarioAtual usuario)
    {
        _ctx = ctx;
        _usuario = usuario;
    }

    // Só os Pokémon dos treinadores do usuário logado
    private IQueryable<Pokemon> MeusPokemons => _ctx.Pokemons.Where(p => p.Treinador!.UsuarioId == _usuario.Id);

    public async Task<List<PokemonResposta>> ListarAsync() =>
        await MeusPokemons.AsNoTracking()
            .OrderBy(p => p.Apelido)
            .Select(p => new PokemonResposta(p.Id, p.Apelido, p.Especie, p.Tipo, p.Nivel, p.Hp, p.Ataque, p.Defesa, p.TreinadorId))
            .ToListAsync();

    public async Task<PokemonResposta> ObterAsync(int id) => Mapear(await BuscarAsync(id));

    public async Task<PokemonResposta> CriarAsync(PokemonEntrada entrada)
    {
        var treinadorId = await ValidarAsync(entrada, null);

        var pokemon = new Pokemon();
        Preencher(pokemon, entrada, treinadorId);
        _ctx.Pokemons.Add(pokemon);
        await _ctx.SaveChangesAsync();
        return Mapear(pokemon);
    }

    public async Task AtualizarAsync(int id, PokemonEntrada entrada)
    {
        var pokemon = await BuscarAsync(id);
        var treinadorId = await ValidarAsync(entrada, id);

        Preencher(pokemon, entrada, treinadorId);
        await _ctx.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var pokemon = await BuscarAsync(id);
        _ctx.Pokemons.Remove(pokemon);
        await _ctx.SaveChangesAsync();
    }

    private async Task<Pokemon> BuscarAsync(int id) =>
        await MeusPokemons.FirstOrDefaultAsync(p => p.Id == id)
        ?? throw new NaoEncontradoException($"Pokémon {id} não encontrado.");

    /// <summary>Valida e devolve o id do treinador. Lança ValidacaoException se algo estiver errado.</summary>
    private async Task<int> ValidarAsync(PokemonEntrada e, int? idAtual)
    {
        // Regras de validação ficam na biblioteca
        var resultado = PokemonValidador.Validar(e.Apelido, e.Especie, e.Tipo, e.Nivel, e.Hp, e.Ataque, e.Defesa);
        var erros = new List<string>(resultado.Erros);

        if (e.TreinadorId is null)
            erros.Add("Selecione um treinador.");

        if (erros.Count > 0)
            throw new ValidacaoException(erros);

        var treinadorId = e.TreinadorId!.Value;

        // Regras de negócio
        if (!await _ctx.Treinadores.AnyAsync(t => t.Id == treinadorId && t.UsuarioId == _usuario.Id))
            throw new ValidacaoException("O treinador informado não existe.");

        var quantidadeNoTime = await _ctx.Pokemons.CountAsync(p => p.TreinadorId == treinadorId && p.Id != idAtual);
        var equipe = EquipeValidador.ValidarCaptura(quantidadeNoTime);
        if (!equipe.EhValido)
            throw new ValidacaoException(equipe.Erros);

        return treinadorId;
    }

    private static void Preencher(Pokemon p, PokemonEntrada e, int treinadorId)
    {
        p.Apelido = e.Apelido!.Trim();
        p.Especie = e.Especie!.Trim();
        p.Tipo = e.Tipo!.Trim();
        p.Nivel = e.Nivel;
        p.Hp = e.Hp;
        p.Ataque = e.Ataque;
        p.Defesa = e.Defesa;
        p.TreinadorId = treinadorId;
    }

    private static PokemonResposta Mapear(Pokemon p) =>
        new(p.Id, p.Apelido, p.Especie, p.Tipo, p.Nivel, p.Hp, p.Ataque, p.Defesa, p.TreinadorId);
}
