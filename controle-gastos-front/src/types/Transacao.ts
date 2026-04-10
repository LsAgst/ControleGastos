export interface Transacao {
  id?: number;
  descricao: string;
  valor: number;
  // 0 = despesa, 1 = receita
  tipo: number;
  categoriaId: number;
  pessoaId: number;
}