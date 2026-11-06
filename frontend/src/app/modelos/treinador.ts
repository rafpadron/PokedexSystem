export interface Treinador {
  id?: number;
  nome: string;
  email: string;
  idade: number;
}

export interface PoderTreinador {
  treinadorId: number;
  nome: string;
  quantidadePokemons: number;
  poderTotal: number;
}
