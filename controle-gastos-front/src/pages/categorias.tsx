import { useEffect, useState } from "react";
import { api, getApiErrorMessage } from "../services/api";
import { Categoria } from "../types/Categoria";

function Categorias() {
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [descricao, setDescricao] = useState("");
  const [finalidade, setFinalidade] = useState(0);
  const [loading, setLoading] = useState(false);

  async function carregarCategorias() {
    setLoading(true);
    try {
      const response = await api.get<Categoria[]>("/Categoria");
      setCategorias(response.data);
    } catch (error) {
      alert(getApiErrorMessage(error));
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    carregarCategorias();
  }, []);

  async function criarCategoria() {
    const descricaoTratada = descricao.trim();

    // Valida antes de enviar.
    if (!descricaoTratada) {
      alert("Descricao e obrigatoria");
      return;
    }

    if (descricaoTratada.length > 400) {
      alert("Descricao deve ter no maximo 400 caracteres");
      return;
    }

    try {
      await api.post("/Categoria", {
        descricao: descricaoTratada,
        finalidade
      });

      setDescricao("");
      setFinalidade(0);

      carregarCategorias();
    } catch (error) {
      alert(getApiErrorMessage(error));
    }
  }

  // Converte código em texto.
  function getFinalidadeTexto(f: number) {
    if (f === 0) return "Receita";
    if (f === 1) return "Despesa";
    if (f === 2) return "Ambas";
    return "Nao definido";
  }

  return (
    <section className="card">
      <h2>Categorias</h2>

      <input
        placeholder="Descrição"
        value={descricao}
        onChange={(e) => setDescricao(e.target.value)}
      />

      <select value={finalidade} onChange={(e) => setFinalidade(Number(e.target.value))}>
        <option value={0}>Receita</option>
        <option value={1}>Despesa</option>
      </select>

      <button onClick={criarCategoria}>Cadastrar</button>

      {loading && <p>Carregando categorias...</p>}

      <h3>Lista</h3>

      <ul>
        {categorias.map((c) => (
          <li key={c.id}>
            {c.descricao} - {getFinalidadeTexto(c.finalidade)}
          </li>
        ))}
      </ul>
    </section>
  );
}

export default Categorias;