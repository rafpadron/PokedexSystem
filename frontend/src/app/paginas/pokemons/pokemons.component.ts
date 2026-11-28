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
  templateUrl: './pokemons.component.html',
  styleUrl: './pokemons.component.css'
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
