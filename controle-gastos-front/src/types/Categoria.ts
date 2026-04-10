// 0=receita, 1=despesa, 2=ambas.
export type FinalidadeCategoria = 0 | 1 | 2;

export interface Categoria {
  id: number;
  descricao: string;
  finalidade: FinalidadeCategoria;
}