export interface Pokemon {
  id?: number;
  apelido: string;
  especie: string;
  tipo: string;
  nivel: number;
  hp: number;
  ataque: number;
  defesa: number;
  treinadorId: number | null;
}

// Opções do <select>. Devem coincidir com a regra da biblioteca de validação.
export const TIPOS_POKEMON = [
  'Normal', 'Fogo', 'Água', 'Grama', 'Elétrico', 'Gelo', 'Lutador', 'Venenoso',
  'Terra', 'Voador', 'Psíquico', 'Inseto', 'Pedra', 'Fantasma', 'Dragão',
  'Sombrio', 'Aço', 'Fada'
];
