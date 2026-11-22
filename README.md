# PokedexSystem

Sistema full stack para gerenciar **treinadores e seus Pokémon**: API REST em **ASP.NET Core 8**, biblioteca de validação publicada como **pacote NuGet** e front-end em **Angular 19**. Trabalho da disciplina Tópicos Framework (ADS — Unianchieta).

## Destaques

- **API REST com 13 endpoints**, autenticação **JWT** e documentação **Swagger/OpenAPI**.
- **Arquitetura em camadas:** Controllers (HTTP) → Services (regras de negócio) → DbContext (EF Core + SQLite).
- **Biblioteca `Pokedex.Validacao`** sem dependência de ASP.NET Core nem EF Core, publicada como **pacote NuGet** versionado com **SemVer** (1.0.0 e 1.1.0) e consumida via `PackageReference`.
- **14 testes unitários com xUnit** cobrindo as regras de validação.
- **Migrations EF Core:** a segunda migration usa `RenameColumn` em vez de `DropColumn` + `AddColumn` para **preservar os dados**.
- **Senhas com hash PBKDF2** e middleware que converte exceções em respostas HTTP (entradas do usuário nunca geram 500).
- **Front-end Angular 19 + TypeScript** com tela de login e rotas protegidas.

## Tecnologias

C# · .NET 8 · ASP.NET Core · Entity Framework Core · SQLite · JWT · Swagger · xUnit · NuGet · Angular 19 · TypeScript

## Arquitetura

```
Angular (frontend)  --HTTP/JSON + JWT-->  API ASP.NET Core
                                            Controllers  -> recebem e devolvem (200, 201, 204, 400, 401, 404)
                                            Services     -> regras de negócio
                                            DbContext    -> EF Core + SQLite
                                            Pokedex.Validacao (pacote NuGet) -> regras de validação
```

Detalhes em [`docs/arquitetura.md`](docs/arquitetura.md).

## Pré-requisitos
- .NET SDK 8 ou superior, Node.js, Angular CLI
- Ferramenta do EF (uma vez): `dotnet tool install --global dotnet-ef`

## Como rodar

### 1. Back-end (primeira vez)
```bash
cd backend
dotnet test Pokedex.Validacao.Testes          # R2: os testes passam
cd PokedexApi
dotnet ef migrations add Inicial               # R5: migration 1 (criação do banco)
dotnet run                                     # aplica as migrations, carrega o seed e sobe em http://localhost:5000
```
Swagger: http://localhost:5000/swagger

### 2. Front-end
```bash
cd frontend
npm install
ng serve                                       # http://localhost:4200
```

## Login padrão (seed)
- usuário: `ash`
- senha: `pikachu123`

## Segunda migration (evolução do modelo — R5)
O campo `Nome` do Pokémon passou a se chamar `Apelido` (a espécie já é o "nome" do Pokémon).
1. `cd backend/PokedexApi && dotnet ef migrations add RenomeiaNomeParaApelido`
2. Abra o arquivo gerado em `Migrations/` e troque o `DropColumn` + `AddColumn` por `RenameColumn` (assim os dados são mantidos). Veja o exemplo no `docs/arquitetura.md`.
3. `dotnet run` (a migration é aplicada ao subir)

## Biblioteca e NuGet (R1, R3)
- `backend/Pokedex.Validacao`: regras de validação, sem dependência de ASP.NET Core nem EF Core.
- `backend/FeedNuGetLocal`: feed local com as versões 1.0.0 e 1.1.0 (veja `Pokedex.Validacao/CHANGELOG.md`).
- Para publicar uma nova versão: altere `<Version>` no `.csproj` e rode
  `dotnet pack Pokedex.Validacao -c Release -o FeedNuGetLocal` (dentro de `backend`).
- A API usa `PackageReference` (não `ProjectReference`); o `backend/nuget.config` aponta para o feed local.
