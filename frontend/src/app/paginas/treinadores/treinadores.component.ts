import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Treinador } from '../../modelos/treinador';
import { extrairErros } from '../../servicos/erros';
import { TreinadorService } from '../../servicos/treinador.service';

@Component({
  selector: 'app-treinadores',
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <h1>Treinadores</h1>

    <form class="cartao" (ngSubmit)="salvar()">
      <h2>{{ form.id ? 'Editar treinador' : 'Novo treinador' }}</h2>
      <label>Nome <input name="nome" [(ngModel)]="form.nome" /></label>
      <label>Email <input name="email" [(ngModel)]="form.email" /></label>
      <label>Idade <input name="idade" type="number" [(ngModel)]="form.idade" /></label>
      @for (e of erros; track e) { <p class="erro">{{ e }}</p> }
      <div class="acoes">
        <button type="submit">{{ form.id ? 'Salvar alterações' : 'Cadastrar' }}</button>
        @if (form.id) { <button type="button" class="secundario" (click)="cancelar()">Cancelar</button> }
      </div>
    </form>

    @if (carregando) { <p>Carregando...</p> }
    @if (!carregando && treinadores.length === 0 && !erroLista) { <p>Nenhum treinador cadastrado.</p> }
    @if (erroLista) { <p class="erro">{{ erroLista }}</p> }

    @if (treinadores.length) {
      <table>
        <thead><tr><th>Nome</th><th>Email</th><th>Idade</th><th>Ações</th></tr></thead>
        <tbody>
          @for (t of treinadores; track t.id) {
            <tr>
              <td>{{ t.nome }}</td>
              <td>{{ t.email }}</td>
              <td>{{ t.idade }}</td>
              <td class="acoes">
                <a [routerLink]="['/treinadores', t.id]">Detalhes</a>
                <button type="button" class="secundario" (click)="editar(t)">Editar</button>
                <button type="button" class="perigo" (click)="excluir(t)">Excluir</button>
              </td>
            </tr>
          }
        </tbody>
      </table>
    }
  `
})
export class TreinadoresComponent implements OnInit {
  private service = inject(TreinadorService);
  treinadores: Treinador[] = [];
  form: Treinador = this.vazio();
  erros: string[] = [];
  erroLista = '';
  carregando = false;

  ngOnInit(): void { this.carregar(); }

  private vazio(): Treinador { return { nome: '', email: '', idade: 10 }; }

  carregar(): void {
    this.carregando = true;
    this.erroLista = '';
    this.service.listar().subscribe({
      next: lista => { this.treinadores = lista; this.carregando = false; },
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

  editar(t: Treinador): void { this.form = { ...t }; this.erros = []; }
  cancelar(): void { this.form = this.vazio(); this.erros = []; }

  excluir(t: Treinador): void {
    if (!confirm('Excluir o treinador ' + t.nome + '?')) return;
    this.service.excluir(t.id!).subscribe({
      next: () => this.carregar(),
      error: err => this.erroLista = extrairErros(err).join(' ')
    });
  }
}
