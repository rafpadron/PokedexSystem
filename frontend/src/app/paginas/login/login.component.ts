import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../servicos/auth.service';
import { extrairErros } from '../../servicos/erros';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="cartao cartao-login">
      <h1>Pokédex — Login</h1>
      <form (ngSubmit)="entrar()">
        <label>Usuário
          <input name="login" [(ngModel)]="login" required autocomplete="username" />
        </label>
        <label>Senha
          <input name="senha" type="password" [(ngModel)]="senha" required autocomplete="current-password" />
        </label>
        @for (e of erros; track e) { <p class="erro">{{ e }}</p> }
        <button type="submit" [disabled]="carregando">{{ carregando ? 'Entrando...' : 'Entrar' }}</button>
      </form>
    </div>
  `
})
export class LoginComponent {
  private auth = inject(AuthService);
  private router = inject(Router);
  login = '';
  senha = '';
  erros: string[] = [];
  carregando = false;

  entrar(): void {
    this.erros = [];
    this.carregando = true;
    this.auth.login(this.login, this.senha).subscribe({
      next: () => this.router.navigate(['/treinadores']),
      error: err => { this.erros = extrairErros(err); this.carregando = false; }
    });
  }
}
