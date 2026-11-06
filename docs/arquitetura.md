# Arquitetura

```
Angular (frontend)  --HTTP/JSON + JWT-->  API ASP.NET Core
                                            Controllers  -> só recebem e devolvem
                                            Services     -> regras de negócio
                                            DbContext    -> EF Core + SQLite (pokedex.db)
                                            Pokedex.Validacao (pacote NuGet) -> regras de validação
```

## Entidades
- **Treinador** (1) — (N) **Pokemon**
- **Usuario** (login da API; senha guardada com hash PBKDF2)

## Onde está cada regra
| Tipo | Onde | Exemplos |
|---|---|---|
| Validação | biblioteca `Pokedex.Validacao` | nível 1–100, tipo válido, email válido, idade 10–120, limite de 6 Pokémon no time |
| Negócio | Services | email único, treinador deve existir, não excluir treinador com Pokémon, poder total |
| HTTP | Controllers | 200, 201 (Location), 204, 400, 404, 401 |

## Versões do pacote (SemVer)
- **1.0.0**: PokemonValidador, TreinadorValidador.
- **1.1.0** (MINOR): EquipeValidador (limite do time). Funcionalidade nova compatível com a 1.0.0.

## Erros
- 400: `{ "erros": ["mensagem", ...] }` (mensagens da biblioteca ou dos Services; JSON malformado também)
- 404: `{ "erros": ["Treinador 99 não encontrado."] }`
- 401: sem token, token expirado ou login inválido
- Um middleware converte exceções em respostas; entradas do usuário nunca geram 500.

## Segunda migration: renomear Nome -> Apelido (Pokemon)
O EF gera `DropColumn` + `AddColumn` (perde dados). Ajuste o método `Up`/`Down` para:
```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.RenameColumn(name: "Nome", table: "Pokemons", newName: "Apelido");
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.RenameColumn(name: "Apelido", table: "Pokemons", newName: "Nome");
}
```
