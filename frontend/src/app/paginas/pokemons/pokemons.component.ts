import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Pokemon, TIPOS_POKEMON } from '../../modelos/pokemon';
import { Treinador } from '../../modelos/treinador';
import { extrairErros } from '../../servicos/erros';
import { PokemonService } from '../../servicos/pokemon.service';
import { TreinadorService } from '../../servicos/treinador.service';

@Component({
  selector: 'app-pokemons',
  standalone: true,
  imports: [FormsModule],
  template: `
    <h1>Pokémons</h1>

    <form class="cartao" (ngSubmit)="salvar()">
      <h2>{{ form.id ? 'Editar Pokémon' : 'Novo Pokémon' }}</h2>
      <label>Apelido <input name="apelido" [(ngModel)]="form.apelido" /></label>
      <label>Espécie <input name="especie" [(ngModel)]="form.especie" /></label>
      <label>Tipo
        <select name="tipo" [(ngModel)]="form.tipo">
          @for (t of tipos; track t) { <option [value]="t">{{ t }}</option> }
        </select>
      </label>
      <label>Nível <input name="nivel" type="number" [(ngModel)]="form.nivel" /></label>
      <label>HP <input name="hp" type="number" [(ngModel)]="form.hp" /></label>
      <label>Ataque <input name="ataque" type="number" [(ngModel)]="form.ataque" /></label>
      <label>Defesa <input name="defesa" type="number" [(ngModel)]="form.defesa" /></label>
      <label>Treinador
        <select name="treinadorId" [(ngModel)]="form.treinadorId">
          <option [ngValue]="null">— selecione —</option>
          @for (t of treinadores; track t.id) { <option [ngValue]="t.id">{{ t.nome }}</option> }
        </select>
      </label>
      @for (e of erros; track e) { <p class="erro">{{ e }}</p> }
      <div class="acoes">
        <button type="submit">{{ form.id ? 'Salvar alterações' : 'Cadastrar' }}</button>
        @if (form.id) { <button type="button" class="secundario" (click)="cancelar()">Cancelar</button> }
      </div>
    </form>

    @if (carregando) { <p>Carregando...</p> }
    @if (erroLista) { <p class="erro">{{ erroLista }}</p> }
    @if (!carregando && pokemons.length === 0 && !erroLista) { <p>Nenhum Pokémon cadastrado.</p> }

    @if (pokemons.length) {
      <table>
        <thead><tr><th>Apelido</th><th>Espécie</th><th>Tipo</th><th>Nível</th><th>HP</th><th>Atq</th><th>Def</th><th>Treinador</th><th>Ações</th></tr></thead>
        <tbody>
          @for (p of pokemons; track p.id) {
            <tr>
              <td>{{ p.apelido }}</td><td>{{ p.especie }}</td><td>{{ p.tipo }}</td>
              <td>{{ p.nivel }}</td><td>{{ p.hp }}</td><td>{{ p.ataque }}</td><td>{{ p.defesa }}</td>
              <td>{{ nomeTreinador(p.treinadorId) }}</td>
              <td class="acoes">
                <button type="button" class="secundario" (click)="editar(p)">Editar</button>
                <button type="button" class="perigo" (click)="excluir(p)">Excluir</button>
              </td>
            </tr>
          }
        </tbody>
      </table>
    }
  `
})
export class PokemonsComponent implements OnInit {
  private service = inject(PokemonService);
  private treinadorService = inject(TreinadorService);
  tipos = TIPOS_POKEMON;
  pokemons: Pokemon[] = [];
  treinadores: Treinador[] = [];
  form: Pokemon = this.vazio();
  erros: string[] = [];
  erroLista = '';
  carregando = false;

  ngOnInit(): void {
    this.treinadorService.listar().subscribe({
      next: t => this.treinadores = t,
      error: err => this.erroLista = extrairErros(err).join(' ')
    });
    this.carregar();
  }

  private vazio(): Pokemon {
    return { apelido: '', especie: '', tipo: TIPOS_POKEMON[0], nivel: 1, hp: 1, ataque: 1, defesa: 1, treinadorId: null };
  }

  nomeTreinador(id: number | null): string {
    return this.treinadores.find(t => t.id === id)?.nome ?? '—';
  }

  carregar(): void {
    this.carregando = true;
    this.erroLista = '';
    this.service.listar().subscribe({
      next: l => { this.pokemons = l; this.carregando = false; },
      error: err => { this.erroLista = extrairErros(err).join(' '); this.carregando = false; }
    });
  }

  salvar(): void {
    this.erros = [];
    const req = this.form.id
      ? this.service.editar(this.form.id, this.form)
      : this.service.cadastrar(this.form);
    (req as any).subscribe({
      next: () => { this.cancelar(); this.carregar(); },
      error: (err: unknown) => this.erros = extrairErros(err)
    });
  }

  editar(p: Pokemon): void { this.form = { ...p }; this.erros = []; }
  cancelar(): void { this.form = this.vazio(); this.erros = []; }

  excluir(p: Pokemon): void {
    if (!confirm('Excluir ' + p.apelido + '?')) return;
    this.service.excluir(p.id!).subscribe({
      next: () => this.carregar(),
      error: err => this.erroLista = extrairErros(err).join(' ')
    });
  }
}
