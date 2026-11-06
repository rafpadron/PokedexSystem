import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './servicos/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    @if (auth.estaLogado()) {
      <nav>
        <strong>Pokédex</strong>
        <a routerLink="/treinadores" routerLinkActive="ativo">Treinadores</a>
        <a routerLink="/pokemons" routerLinkActive="ativo">Pokémons</a>
        <button type="button" class="secundario" (click)="auth.logout()">Sair</button>
      </nav>
    }
    <main><router-outlet /></main>
  `
})
export class AppComponent {
  auth = inject(AuthService);
}
