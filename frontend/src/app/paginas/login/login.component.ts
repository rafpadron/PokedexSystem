import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../servicos/auth.service';
import { extrairErros } from '../../servicos/erros';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  private auth = inject(AuthService);
  private router = inject(Router);
  login = '';
  senha = '';
  erros: string[] = [];
  carregando = false;
  modoRegistro = false;

  alternarModo(): void {
    this.modoRegistro = !this.modoRegistro;
    this.erros = [];
  }

  enviar(): void {
    this.erros = [];
    this.carregando = true;
    const acao = this.modoRegistro
      ? this.auth.registrar(this.login, this.senha)
      : this.auth.login(this.login, this.senha);
    acao.subscribe({
      next: () => this.router.navigate(['/treinadores']),
      error: err => { this.erros = extrairErros(err); this.carregando = false; }
    });
  }
}
