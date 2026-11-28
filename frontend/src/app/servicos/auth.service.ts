import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { API_URL } from '../config';
import { LoginResposta } from '../modelos/auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private readonly chaveToken = 'pokedex_token';
  private readonly chaveExpiracao = 'pokedex_expiracao';

  login(login: string, senha: string): Observable<LoginResposta> {
    return this.http.post<LoginResposta>(`${API_URL}/auth/login`, { login, senha }).pipe(
      tap(r => this.salvarSessao(r))
    );
  }

  registrar(login: string, senha: string): Observable<LoginResposta> {
    return this.http.post<LoginResposta>(`${API_URL}/auth/registrar`, { login, senha }).pipe(
      tap(r => this.salvarSessao(r))
    );
  }

  private salvarSessao(r: LoginResposta): void {
    localStorage.setItem(this.chaveToken, r.token);
    localStorage.setItem(this.chaveExpiracao, r.expiraEm);
  }

  logout(): void {
    localStorage.removeItem(this.chaveToken);
    localStorage.removeItem(this.chaveExpiracao);
    this.router.navigate(['/login']);
  }

  get token(): string | null {
    return localStorage.getItem(this.chaveToken);
  }

  estaLogado(): boolean {
    const token = this.token;
    const exp = localStorage.getItem(this.chaveExpiracao);
    if (!token || !exp) return false;
    return new Date(exp).getTime() > Date.now();
  }
}
