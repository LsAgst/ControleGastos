import { useEffect, useState } from "react";
import { api, getApiErrorMessage } from "../services/api";
import { RelatorioPorPessoa } from "../types/Relatorio";
import { Categoria } from "../types/Categoria";
import { Transacao } from "../types/Transacao";

interface TotalPorCategoria {
  categoriaId: number;
  descricao: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

function Dashboard() {
  const [relatorio, setRelatorio] = useState<RelatorioPorPessoa | null>(null);
  const [totaisPorCategoria, setTotaisPorCategoria] = useState<TotalPorCategoria[]>([]);
  const [totalGeralCategorias, setTotalGeralCategorias] = useState({
    totalReceitas: 0,
    totalDespesas: 0,
    saldoLiquido: 0
  });
  const [loading, setLoading] = useState(false);

  async function carregarRelatorio() {
    setLoading(true);
    try {
      // Carrega tudo em paralelo.
      const [relatorioResponse, categoriasResponse, transacoesResponse] = await Promise.all([
        api.get<RelatorioPorPessoa>("/Relatorio/por-pessoa"),
        api.get<Categoria[]>("/Categoria"),
        api.get<Transacao[]>("/Transacao")
      ]);

      setRelatorio(relatorioResponse.data);

      const categoriasOrdenadas = [...categoriasResponse.data].sort((a, b) =>
        a.descricao.localeCompare(b.descricao, "pt-BR")
      );

      // calcula totais por categoria.
      const totaisCalculados = categoriasOrdenadas.map((categoria) => {
        const transacoesDaCategoria = transacoesResponse.data.filter(
          (transacao) => transacao.categoriaId === categoria.id
        );

        const totalReceitas = transacoesDaCategoria
          .filter((transacao) => transacao.tipo === 1)
          .reduce((acumulador, transacao) => acumulador + transacao.valor, 0);

        const totalDespesas = transacoesDaCategoria
          .filter((transacao) => transacao.tipo === 0)
          .reduce((acumulador, transacao) => acumulador + transacao.valor, 0);

        return {
          categoriaId: categoria.id,
          descricao: categoria.descricao,
          totalReceitas,
          totalDespesas,
          saldo: totalReceitas - totalDespesas
        };
      });

      const totalReceitasGeral = totaisCalculados.reduce(
        (acumulador, categoria) => acumulador + categoria.totalReceitas,
        0
      );

      const totalDespesasGeral = totaisCalculados.reduce(
        (acumulador, categoria) => acumulador + categoria.totalDespesas,
        0
      );

      // Atualiza o total geral das categorias.
      setTotaisPorCategoria(totaisCalculados);
      setTotalGeralCategorias({
        totalReceitas: totalReceitasGeral,
        totalDespesas: totalDespesasGeral,
        saldoLiquido: totalReceitasGeral - totalDespesasGeral
      });
    } catch (error) {
      alert(getApiErrorMessage(error));
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    carregarRelatorio();
  }, []);

  return (
    <section className="card">
      <h2>Dashboard</h2>
      <button onClick={carregarRelatorio}>Atualizar relatorio</button>

      {loading && <p>Carregando relatorio...</p>}

      {relatorio && (
        <>
          <h3>Total geral</h3>
          <p>Receitas: R$ {relatorio.totalGeral.totalReceitas.toFixed(2)}</p>
          <p>Despesas: R$ {relatorio.totalGeral.totalDespesas.toFixed(2)}</p>
          <p>Saldo liquido: R$ {relatorio.totalGeral.saldoLiquido.toFixed(2)}</p>

          <h3>Por pessoa</h3>
          <ul>
            {relatorio.pessoas.map((pessoa) => (
              <li key={pessoa.pessoaId}>
                {pessoa.nome} - Receitas: R$ {pessoa.totalReceitas.toFixed(2)} - Despesas: R$ {pessoa.totalDespesas.toFixed(2)} - Saldo: R$ {pessoa.saldo.toFixed(2)}
              </li>
            ))}
          </ul>

          <h3>Totais por categoria</h3>
          <ul>
            {totaisPorCategoria.map((categoria) => (
              <li key={categoria.categoriaId}>
                {categoria.descricao} - Receitas: R$ {categoria.totalReceitas.toFixed(2)} - Despesas: R$ {categoria.totalDespesas.toFixed(2)} - Saldo: R$ {categoria.saldo.toFixed(2)}
              </li>
            ))}
          </ul>

          <p>
            Total geral das categorias - Receitas: R$ {totalGeralCategorias.totalReceitas.toFixed(2)} - Despesas: R$ {totalGeralCategorias.totalDespesas.toFixed(2)} - Saldo liquido: R$ {totalGeralCategorias.saldoLiquido.toFixed(2)}
          </p>
        </>
      )}
    </section>
  );
}

export default Dashboard;