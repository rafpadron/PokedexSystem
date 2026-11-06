namespace Pokedex.Validacao;

/// <summary>Resultado de uma validação: lista de mensagens de erro (vazia = válido).</summary>
public sealed class ResultadoValidacao
{
    private readonly List<string> _erros = new();

    public bool EhValido => _erros.Count == 0;
    public IReadOnlyList<string> Erros => _erros;

    internal void Adicionar(string erro) => _erros.Add(erro);
}
