using System.Text.RegularExpressions;

namespace Pokedex.Validacao;

/// <summary>Regras de validação da entidade Treinador.</summary>
public static class TreinadorValidador
{
    private static readonly Regex FormatoEmail =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public static ResultadoValidacao Validar(string? nome, string? email, int idade)
    {
        var resultado = new ResultadoValidacao();

        // Regra 1: nome obrigatório, de 2 a 50 caracteres
        var nomeLimpo = nome?.Trim() ?? string.Empty;
        if (nomeLimpo.Length == 0)
            resultado.Adicionar("O nome do treinador é obrigatório.");
        else if (nomeLimpo.Length < 2 || nomeLimpo.Length > 50)
            resultado.Adicionar("O nome do treinador deve ter entre 2 e 50 caracteres.");

        // Regra 2: email obrigatório e em formato válido
        var emailLimpo = email?.Trim() ?? string.Empty;
        if (emailLimpo.Length == 0)
            resultado.Adicionar("O email é obrigatório.");
        else if (!FormatoEmail.IsMatch(emailLimpo))
            resultado.Adicionar("O email informado não é válido.");

        // Regra 3: idade mínima de 10 e máxima de 120 anos
        if (idade < 10 || idade > 120)
            resultado.Adicionar("A idade deve estar entre 10 e 120 anos.");

        return resultado;
    }
}
