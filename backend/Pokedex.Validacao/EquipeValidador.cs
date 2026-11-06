namespace Pokedex.Validacao;

/// <summary>Regra do time do treinador (adicionada na versão 1.1.0).</summary>
public static class EquipeValidador
{
    public const int LimiteEquipe = 6;

    /// <param name="quantidadeAtual">Quantos Pokémon o treinador já tem no time.</param>
    public static ResultadoValidacao ValidarCaptura(int quantidadeAtual)
    {
        var resultado = new ResultadoValidacao();

        if (quantidadeAtual >= LimiteEquipe)
            resultado.Adicionar($"O time já está completo (máximo de {LimiteEquipe} Pokémon por treinador).");

        return resultado;
    }
}
