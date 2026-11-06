import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../config';
import { Pokemon } from '../modelos/pokemon';

@Injectable({ providedIn: 'root' })
export class PokemonService {
  private http = inject(HttpClient);
  private url = `${API_URL}/pokemons`;

  listar(): Observable<Pokemon[]> { return this.http.get<Pokemon[]>(this.url); }
  cadastrar(p: Pokemon): Observable<Pokemon> { return this.http.post<Pokemon>(this.url, p); }
  editar(id: number, p: Pokemon): Observable<void> { return this.http.put<void>(`${this.url}/${id}`, p); }
  excluir(id: number): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
}
