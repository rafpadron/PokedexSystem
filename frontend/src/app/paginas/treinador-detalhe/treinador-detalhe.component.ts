import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Pokemon } from '../../modelos/pokemon';
import { PoderTreinador, Treinador } from '../../modelos/treinador';
import { extrairErros } from '../../servicos/erros';
import { TreinadorService } from '../../servicos/treinador.service';

// Tela do relacionamento 1:N (treinador -> pokémons) + relatório de poder total
@Component({
  selector: 'app-treinador-detalhe',
  standalone: true,
  imports: [RouterLink],
  template: `
    <a routerLink="/treinadores">← Voltar</a>
    @if (erro) { <p class="erro">{{ erro }}</p> }

    @if (treinador) {
      <h1>{{ treinador.nome }}</h1>
      <p>{{ treinador.email }} · {{ treinador.idade }} anos</p>

      @if (poder) {
        <div class="cartao">
          <h2>Poder total do time</h2>
          <p class="destaque">{{ poder.poderTotal }}</p>
          <p>{{ poder.quantidadePokemons }} Pokémon(s) (soma de HP + ataque + defesa)</p>
        </div>
      }

      <h2>Pokémons capturados</h2>
      @if (pokemons.length === 0) { <p>Este treinador ainda não tem Pokémon.</p> }
      @if (pokemons.length) {
        <table>
          <thead><tr><th>Apelido</th><th>Espécie</th><th>Tipo</th><th>Nível</th><th>HP</th><th>Ataque</th><th>Defesa</th></tr></thead>
          <tbody>
            @for (p of pokemons; track p.id) {
              <tr>
                <td>{{ p.apelido }}</td><td>{{ p.especie }}</td><td>{{ p.tipo }}</td>
                <td>{{ p.nivel }}</td><td>{{ p.hp }}</td><td>{{ p.ataque }}</td><td>{{ p.defesa }}</td>
              </tr>
            }
          </tbody>
        </table>
      }
    }
  `
})
export class TreinadorDetalheComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private service = inject(TreinadorService);
  treinador?: Treinador;
  pokemons: Pokemon[] = [];
  poder?: PoderTreinador;
  erro = '';

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.service.obter(id).subscribe({
      next: t => this.treinador = t,
      error: err => this.erro = extrairErros(err).join(' ')
    });
    this.service.listarPokemons(id).subscribe({
      next: p => this.pokemons = p,
      error: err => this.erro = extrairErros(err).join(' ')
    });
    this.service.obterPoder(id).subscribe({
      next: p => this.poder = p,
      error: err => this.erro = extrairErros(err).join(' ')
    });
  }
}
