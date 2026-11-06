import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../config';
import { Pokemon } from '../modelos/pokemon';
import { PoderTreinador, Treinador } from '../modelos/treinador';

@Injectable({ providedIn: 'root' })
export class TreinadorService {
  private http = inject(HttpClient);
  private url = `${API_URL}/treinadores`;

  listar(): Observable<Treinador[]> { return this.http.get<Treinador[]>(this.url); }
  obter(id: number): Observable<Treinador> { return this.http.get<Treinador>(`${this.url}/${id}`); }
  cadastrar(t: Treinador): Observable<Treinador> { return this.http.post<Treinador>(this.url, t); }
  editar(id: number, t: Treinador): Observable<void> { return this.http.put<void>(`${this.url}/${id}`, t); }
  excluir(id: number): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }

  // Relacionamento 1:N e relatório/cálculo
  listarPokemons(id: number): Observable<Pokemon[]> { return this.http.get<Pokemon[]>(`${this.url}/${id}/pokemons`); }
  obterPoder(id: number): Observable<PoderTreinador> { return this.http.get<PoderTreinador>(`${this.url}/${id}/poder`); }
}
