namespace Pokedex.Validacao;

/// <summary>Regras de validação da entidade Pokémon.</summary>
public static class PokemonValidador
{
    public static ResultadoValidacao Validar(
        string? nome, string? especie, string? tipo,
        int nivel, int hp, int ataque, int defesa)
    {
        var resultado = new ResultadoValidacao();

        // Regra 1: nome obrigatório, de 2 a 20 caracteres
        var nomeLimpo = nome?.Trim() ?? string.Empty;
        if (nomeLimpo.Length == 0)
            resultado.Adicionar("O nome do Pokémon é obrigatório.");
        else if (nomeLimpo.Length < 2 || nomeLimpo.Length > 20)
            resultado.Adicionar("O nome do Pokémon deve ter entre 2 e 20 caracteres.");

        // Regra 2: espécie obrigatória
        if (string.IsNullOrWhiteSpace(especie))
            resultado.Adicionar("A espécie do Pokémon é obrigatória.");

        // Regra 3: tipo dentro da lista de tipos válidos
        if (string.IsNullOrWhiteSpace(tipo) ||
            !TiposPokemon.Validos.Contains(tipo.Trim(), StringComparer.OrdinalIgnoreCase))
            resultado.Adicionar("O tipo informado não é válido.");

        // Regra 4: nível entre 1 e 100
        if (nivel < 1 || nivel > 100)
            resultado.Adicionar("O nível deve estar entre 1 e 100.");

        // Regra 5: HP entre 1 e 999
        if (hp < 1 || hp > 999)
            resultado.Adicionar("O HP deve estar entre 1 e 999.");

        // Regra 6: ataque e defesa entre 1 e 255
        if (ataque < 1 || ataque > 255)
            resultado.Adicionar("O ataque deve estar entre 1 e 255.");
        if (defesa < 1 || defesa > 255)
            resultado.Adicionar("A defesa deve estar entre 1 e 255.");

        return resultado;
    }
}
