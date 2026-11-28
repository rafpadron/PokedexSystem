import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Pokemon } from '../../modelos/pokemon';
import { PoderTreinador, Treinador } from '../../modelos/treinador';
import { extrairErros } from '../../servicos/erros';
import { TreinadorService } from '../../servicos/treinador.service';

// Tela do relacionamento 1:N (treinador -> pokémons) + relatório de poder total
@Component({
  selector: 'app-treinador-detalhe',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './treinador-detalhe.component.html',
  styleUrl: './treinador-detalhe.component.css'
})
export class TreinadorDetalheComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private service = inject(TreinadorService);
  treinador?: Treinador;
  pokemons: Pokemon[] = [];
  poder?: PoderTreinador;
  erro = '';

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.service.obter(id).subscribe({
      next: t => this.treinador = t,
      error: err => this.erro = extrairErros(err).join(' ')
    });
    this.service.listarPokemons(id).subscribe({
      next: p => this.pokemons = p,
      error: err => this.erro = extrairErros(err).join(' ')
    });
    this.service.obterPoder(id).subscribe({
      next: p => this.poder = p,
      error: err => this.erro = extrairErros(err).join(' ')
    });
  }
}
