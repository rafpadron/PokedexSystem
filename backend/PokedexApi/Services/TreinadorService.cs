using Microsoft.EntityFrameworkCore;
using Pokedex.Validacao;
using PokedexApi.Dados;
using PokedexApi.Excecoes;
using PokedexApi.Modelos;

namespace PokedexApi.Services;

public interface ITreinadorService
{
    Task<List<TreinadorResposta>> ListarAsync();
    Task<TreinadorResposta> ObterAsync(int id);
    Task<TreinadorResposta> CriarAsync(TreinadorEntrada entrada);
    Task AtualizarAsync(int id, TreinadorEntrada entrada);
    Task ExcluirAsync(int id);
    Task<List<PokemonResposta>> ListarPokemonsAsync(int id);
    Task<PoderTreinadorResposta> ObterPoderAsync(int id);
}

public class TreinadorService : ITreinadorService
{
    private readonly PokedexContext _ctx;
    private readonly IUsuarioAtual _usuario;

    public TreinadorService(PokedexContext ctx, IUsuarioAtual usuario)
    {
        _ctx = ctx;
        _usuario = usuario;
    }

    // Só os treinadores do usuário logado
    private IQueryable<Treinador> MeusTreinadores => _ctx.Treinadores.Where(t => t.UsuarioId == _usuario.Id);

    public async Task<List<TreinadorResposta>> ListarAsync() =>
        await MeusTreinadores.AsNoTracking()
            .OrderBy(t => t.Nome)
            .Select(t => new TreinadorResposta(t.Id, t.Nome, t.Email, t.Idade))
            .ToListAsync();

    public async Task<TreinadorResposta> ObterAsync(int id)
    {
        var t = await BuscarAsync(id);
        return Mapear(t);
    }

    public async Task<TreinadorResposta> CriarAsync(TreinadorEntrada entrada)
    {
        await ValidarAsync(entrada, null);

        var treinador = new Treinador
        {
            Nome = entrada.Nome!.Trim(),
            Email = entrada.Email!.Trim(),
            Idade = entrada.Idade,
            UsuarioId = _usuario.Id
        };
        _ctx.Treinadores.Add(treinador);
        await _ctx.SaveChangesAsync();
        return Mapear(treinador);
    }

    public async Task AtualizarAsync(int id, TreinadorEntrada entrada)
    {
        var treinador = await BuscarAsync(id);
        await ValidarAsync(entrada, id);

        treinador.Nome = entrada.Nome!.Trim();
        treinador.Email = entrada.Email!.Trim();
        treinador.Idade = entrada.Idade;
        await _ctx.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var treinador = await BuscarAsync(id);

        // Regra de negócio: não exclui treinador que ainda tem Pokémon
        if (await _ctx.Pokemons.AnyAsync(p => p.TreinadorId == id))
            throw new ValidacaoException("Não é possível excluir um treinador que ainda possui Pokémon.");

        _ctx.Treinadores.Remove(treinador);
        await _ctx.SaveChangesAsync();
    }

    public async Task<List<PokemonResposta>> ListarPokemonsAsync(int id)
    {
        await BuscarAsync(id);
        return await _ctx.Pokemons.AsNoTracking()
            .Where(p => p.TreinadorId == id)
            .OrderBy(p => p.Apelido)
            .Select(p => new PokemonResposta(p.Id, p.Apelido, p.Especie, p.Tipo, p.Nivel, p.Hp, p.Ataque, p.Defesa, p.TreinadorId))
            .ToListAsync();
    }

    // Relatório/cálculo: poder total do time = soma de HP + ataque + defesa
    public async Task<PoderTreinadorResposta> ObterPoderAsync(int id)
    {
        var treinador = await BuscarAsync(id);
        var pokemons = await _ctx.Pokemons.AsNoTracking()
            .Where(p => p.TreinadorId == id)
            .Select(p => new { p.Hp, p.Ataque, p.Defesa })
            .ToListAsync();

        var poderTotal = pokemons.Sum(p => p.Hp + p.Ataque + p.Defesa);
        return new PoderTreinadorResposta(treinador.Id, treinador.Nome, pokemons.Count, poderTotal);
    }

    private async Task<Treinador> BuscarAsync(int id) =>
        await MeusTreinadores.FirstOrDefaultAsync(t => t.Id == id)
        ?? throw new NaoEncontradoException($"Treinador {id} não encontrado.");

    private async Task ValidarAsync(TreinadorEntrada entrada, int? idAtual)
    {
        // Regras de validação ficam na biblioteca
        var resultado = TreinadorValidador.Validar(entrada.Nome, entrada.Email, entrada.Idade);
        if (!resultado.EhValido)
            throw new ValidacaoException(resultado.Erros);

        // Regra de negócio: email único entre os treinadores do usuário
        var email = entrada.Email!.Trim().ToLower();
        var duplicado = await MeusTreinadores.AnyAsync(t => t.Email.ToLower() == email && t.Id != idAtual);
        if (duplicado)
            throw new ValidacaoException("Já existe um treinador com este email.");
    }

    private static TreinadorResposta Mapear(Treinador t) => new(t.Id, t.Nome, t.Email, t.Idade);
}
