export interface RelatorioPessoa {
  pessoaId: number;
  nome: string;
  totalReceitas: number;
  totalDespesas: number;
  // receitas - despesas
  saldo: number;
}

export interface RelatorioTotalGeral {
  totalReceitas: number;
  totalDespesas: number;
  // totalReceitas - totalDespesas
  saldoLiquido: number;
}

export interface RelatorioPorPessoa {
  pessoas: RelatorioPessoa[];
  totalGeral: RelatorioTotalGeral;
}