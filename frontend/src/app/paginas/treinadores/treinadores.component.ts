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
  templateUrl: './treinadores.component.html',
  styleUrl: './treinadores.component.css'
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
