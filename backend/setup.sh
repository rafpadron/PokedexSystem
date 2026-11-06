#!/usr/bin/env bash
# Rode dentro de /backend (requer .NET SDK 8+). Gera solução e projetos.
set -e
dotnet new sln -n PokedexSystem

dotnet new classlib -n Pokedex.Validacao -f net8.0 -o Pokedex.Validacao --force
dotnet new xunit    -n Pokedex.Validacao.Testes -f net8.0 -o Pokedex.Validacao.Testes --force
dotnet new webapi   -n PokedexApi -f net8.0 -o PokedexApi --use-controllers --force

dotnet sln add Pokedex.Validacao Pokedex.Validacao.Testes PokedexApi
dotnet add Pokedex.Validacao.Testes reference Pokedex.Validacao

# Pacotes da API (a biblioteca Validacao entra via PackageReference depois do dotnet pack)
dotnet add PokedexApi package Microsoft.EntityFrameworkCore.Sqlite --version 8.*
dotnet add PokedexApi package Microsoft.EntityFrameworkCore.Design --version 8.*
dotnet add PokedexApi package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.*

# Empacotar e publicar no feed local (rode ao ter a biblioteca pronta):
#   dotnet pack Pokedex.Validacao -c Release -o ./FeedNuGetLocal
#   dotnet add PokedexApi package Pokedex.Validacao --version 1.0.0
echo "OK. Ferramenta EF: dotnet tool install --global dotnet-ef"
