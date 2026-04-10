import { useEffect, useState } from "react";
import { api, getApiErrorMessage } from "../services/api";
import { Pessoa } from "../types/Pessoa";
import { Categoria } from "../types/Categoria";
import { Transacao } from "../types/Transacao";

function Transacoes() {
  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState(0);
  const [tipo, setTipo] = useState(0);

  const [pessoaId, setPessoaId] = useState(0);
  const [categoriaId, setCategoriaId] = useState(0);

  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [filtroPessoa, setFiltroPessoa] = useState("todos");
  const [loading, setLoading] = useState(false);

  async function carregarDados() {
    setLoading(true);
    try {
      // Carrega tudo em paralelo.
      const [pessoasRes, categoriasRes, transacoesRes] = await Promise.all([
        api.get<Pessoa[]>("/Pessoa"),
        api.get<Categoria[]>("/Categoria"),
        api.get<Transacao[]>("/Transacao")
      ]);

      setPessoas(pessoasRes.data);
      setCategorias(categoriasRes.data);
      setTransacoes(transacoesRes.data);
    } catch (error) {
      alert(getApiErrorMessage(error));
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    carregarDados();
  }, []);

  const pessoaSelecionada = pessoas.find((p) => p.id === pessoaId);
  const pessoaEhMenorDeIdade = Boolean(
    pessoaSelecionada && pessoaSelecionada.idade < 18
  );

  // Menor de idade não pode lançar receita.
  useEffect(() => {
    if (pessoaEhMenorDeIdade && tipo === 1) {
      setTipo(0);
      setCategoriaId(0);
    }
  }, [pessoaEhMenorDeIdade, tipo]);

  // Filtra categorias pelo tipo.
  const categoriasDisponiveis = categorias.filter((c) => {
    if (tipo === 0) {
      return c.finalidade === 1 || c.finalidade === 2;
    }

    return c.finalidade === 0 || c.finalidade === 2;
  });

  async function criarTransacao() {
    const descricaoTratada = descricao.trim();

    // Valida antes de enviar.
    if (!descricaoTratada) {
      alert("Descricao e obrigatoria");
      return;
    }

    if (valor <= 0) {
      alert("Valor deve ser positivo");
      return;
    }

    if (pessoaId <= 0) {
      alert("Selecione uma pessoa");
      return;
    }

    if (categoriaId <= 0) {
      alert("Selecione uma categoria");
      return;
    }

    if (pessoaEhMenorDeIdade && tipo === 1) {
      alert("Menor de idade só pode ter despesas");
      return;
    }

    const categoriaSelecionada = categorias.find((c) => c.id === categoriaId);

    if (!categoriaSelecionada) {
      alert("Categoria nao encontrada");
      return;
    }

    if (tipo === 0 && categoriaSelecionada.finalidade === 0) {
      alert("Transacao do tipo 'Despesa' nao pode usar categoria com finalidade 'Receita'");
      return;
    }

    if (tipo === 1 && categoriaSelecionada.finalidade === 1) {
      alert("Transacao do tipo 'Receita' nao pode usar categoria com finalidade 'Despesa'");
      return;
    }

    try {
      await api.post("/Transacao", {
        descricao: descricaoTratada,
        valor,
        tipo,
        categoriaId,
        pessoaId
      });

      alert("Transacao criada");

      setDescricao("");
      setValor(0);
      setTipo(0);
      setCategoriaId(0);
      carregarDados();
    } catch (error) {
      alert(getApiErrorMessage(error));
    }
  }

  // Helpers para exibição.
  function getNomePessoa(id: number) {
    return pessoas.find((p) => p.id === id)?.nome ?? "Pessoa nao encontrada";
  }

  function getDescricaoCategoria(id: number) {
    return (
      categorias.find((c) => c.id === id)?.descricao ??
      "Categoria nao encontrada"
    );
  }

  function getTipoTexto(valorTipo: number) {
    return valorTipo === 1 ? "Receita" : "Despesa";
  }

  return (
    <section className="card">
      <h2>Nova Transação</h2>

      <input
        placeholder="Descrição"
        value={descricao}
        onChange={(e) => setDescricao(e.target.value)}
      />

      <input
        type="number"
        placeholder="Valor"
        min={0}
        step="0.01"
        value={valor}
        onChange={(e) => setValor(Number(e.target.value))}
      />

      <select
        value={tipo}
        onChange={(e) => {
          setTipo(Number(e.target.value));
          setCategoriaId(0);
        }}
      >
        <option value={0}>Despesa</option>
        <option value={1} disabled={pessoaEhMenorDeIdade}>
          Receita
        </option>
      </select>

      <select
        value={pessoaId}
        onChange={(e) => {
          setPessoaId(Number(e.target.value));
          setCategoriaId(0);
        }}
      >
        <option value={0}>Selecione a pessoa</option>
        {pessoas.map((p) => (
          <option key={p.id} value={p.id}>
            {p.nome}
          </option>
        ))}
      </select>

      <select value={categoriaId} onChange={(e) => setCategoriaId(Number(e.target.value))}>
        <option value={0}>Selecione a categoria</option>
        {categoriasDisponiveis.map((c) => (
          <option key={c.id} value={c.id}>
            {c.descricao}
          </option>
        ))}
      </select>

      {pessoaEhMenorDeIdade && (
        <p style={{ marginTop: 8, color: "#b45309" }}>
          Pessoa menor de idade: apenas transacoes do tipo despesa sao permitidas.
        </p>
      )}

      <button onClick={criarTransacao}>Salvar</button>

      {loading && <p>Carregando transacoes...</p>}

      <h3>Transacoes cadastradas</h3>
      <select
        value={filtroPessoa}
        onChange={(e) => setFiltroPessoa(e.target.value)}
      >
        <option value="todos">Todos</option>
        {[...pessoas]
          .sort((a, b) => a.nome.localeCompare(b.nome, "pt-BR"))
          .map((p) => (
            <option key={p.id} value={String(p.id)}>
              {p.nome}
            </option>
          ))}
      </select>

      <ul>
        {[...transacoes]
          .filter((t) =>
            filtroPessoa === "todos" ? true : t.pessoaId === Number(filtroPessoa)
          )
          .sort((a, b) =>
            getNomePessoa(a.pessoaId).localeCompare(getNomePessoa(b.pessoaId), "pt-BR")
          )
          .map((t) => (
          <li key={t.id}>
            {getNomePessoa(t.pessoaId)} - {getTipoTexto(t.tipo)} - {getDescricaoCategoria(t.categoriaId)} - {t.descricao} - R$ {t.valor.toFixed(2)}
          </li>
          ))}
      </ul>
    </section>
  );
}

export default Transacoes;