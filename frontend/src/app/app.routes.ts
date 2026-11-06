import { Routes } from '@angular/router';
import { authGuard } from './guardas/auth.guard';
import { LoginComponent } from './paginas/login/login.component';
import { PokemonsComponent } from './paginas/pokemons/pokemons.component';
import { TreinadorDetalheComponent } from './paginas/treinador-detalhe/treinador-detalhe.component';
import { TreinadoresComponent } from './paginas/treinadores/treinadores.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'treinadores', component: TreinadoresComponent, canActivate: [authGuard] },
  { path: 'treinadores/:id', component: TreinadorDetalheComponent, canActivate: [authGuard] },
  { path: 'pokemons', component: PokemonsComponent, canActivate: [authGuard] },
  { path: '', redirectTo: 'treinadores', pathMatch: 'full' },
  { path: '**', redirectTo: 'treinadores' }
];
